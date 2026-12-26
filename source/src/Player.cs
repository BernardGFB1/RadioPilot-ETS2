using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using Windows.Media.Control;
using Windows.Storage.Streams;
using System.IO;
using Session = Windows.Media.Control.GlobalSystemMediaTransportControlsSession;
using Manager = Windows.Media.Control.GlobalSystemMediaTransportControlsSessionManager;
using Playback = Windows.Media.Control.GlobalSystemMediaTransportControlsSessionPlaybackStatus;

namespace RadioPilot {
    class Track {
        public string Title, Artist;
        public bool Playing, Available;
        public BitmapImage Art;
    }
    class Player {
        public static readonly string[] Names = { "Spotify", "Apple Music" };
        public static readonly string[] Files = { "Spotify.exe", "AppleMusic.exe" };
        Manager manager;
        readonly SemaphoreSlim init = new SemaphoreSlim(1);
        readonly SemaphoreSlim audio = new SemaphoreSlim(1);
        string previous;
        BitmapImage art;
        public static bool Matches(string id, int player) {
            if (string.IsNullOrEmpty(id)) return false;
            string name = id.Substring(id.LastIndexOf('\\')+1).ToLowerInvariant();
            return player == 0 ? name == "spotify.exe" || name == "spotify" ||
                name.StartsWith("spotifyab.spotifymusic_") || name == "spotify.spotify" :
                name == "applemusic.exe" || name.StartsWith("appleinc.applemusic_",StringComparison.Ordinal) ||
                name.StartsWith("appleinc.applemusicwin_",StringComparison.Ordinal) ||
                name == "applemusic" || name == "apple music";
        }
        async Task<Session> Find(int player) {
            await init.WaitAsync();
            try {
                if (manager == null) manager = await Manager.RequestAsync();
                var current = manager.GetCurrentSession();
                if (current != null && Matches(current.SourceAppUserModelId, player)) return current;
                return manager.GetSessions().FirstOrDefault(s => Matches(s.SourceAppUserModelId, player));
            } catch {
                manager = null;
                throw;
            } finally { init.Release(); }
        }
        public async Task<Track> Now(int player) {
            var t = new Track();
            var session = await Find(player);
            if (session == null) { previous = null; return t; }
            t.Available = true;
            t.Playing = session.GetPlaybackInfo()?.PlaybackStatus == Playback.Playing;
            var media = await session.TryGetMediaPropertiesAsync();
            t.Title = media?.Title;
            t.Artist = media?.Artist;
            string key = player+"\n"+t.Title+"\n"+t.Artist;
            if (key != previous) {
                previous = key;
                art = null;
                try {
                    var thumb = media?.Thumbnail;
                    if (thumb != null) {
                        using (var stream = await thumb.OpenReadAsync()) {
                            if (stream.Size > 0 && stream.Size <= 8000000) {
                                using (var reader = new DataReader(stream.GetInputStreamAt(0))) {
                                    var bytes = new byte[await reader.LoadAsync((uint)stream.Size)];
                                    reader.ReadBytes(bytes);
                                    using (var memory = new MemoryStream(bytes)) {
                                        var b = new BitmapImage();
                                        b.BeginInit();
                                        b.CacheOption = BitmapCacheOption.OnLoad;
                                        b.DecodePixelWidth = 416;
                                        b.StreamSource = memory;
                                        b.EndInit();
                                        b.Freeze();
                                        art = b;
                                    }
                                }
                            }
                        }
                    }
                } catch (Exception) { /* Artwork is optional. */ }
            }
            t.Art = art;
            return t;
        }
        public async Task<bool> Available(int player) => (await Find(player))!=null;
        public async Task<bool> SetPlaying(int player,bool play) {
            var session=await Find(player);
            if (session==null) return !play;
            return await SetSessionPlaying(session,play);
        }
        internal static async Task<bool> SetSessionPlaying(Session session,bool play) {
            var state=session.GetPlaybackInfo()?.PlaybackStatus;
            if (play && state==Playback.Playing) return true;
            if (!play && (state==Playback.Paused || state==Playback.Stopped)) return true;
            if (play) return await session.TryPlayAsync();
            return await session.TryPauseAsync();
        }
        public async Task<string> Transport(int player, Cmd command) {
            var session = await Find(player);
            if (session == null) return L.StartTrack+Names[player]+".";
            bool ok;
            switch (command) {
                case Cmd.Previous: ok = await session.TrySkipPreviousAsync(); break;
                case Cmd.Next: ok = await session.TrySkipNextAsync(); break;
                case Cmd.Play: ok = await session.TryTogglePlayPauseAsync(); break;
                default: throw new ArgumentOutOfRangeException();
            }
            return ok ? null : Names[player]+L.Rejected;
        }
        public async Task<Tuple<int,bool>> Volume(int player, int delta) {
            await audio.WaitAsync();
            try {
                return await Task.Run(() => {
                    int muted;
                    int level = Native.Mixer(Files[player],delta,out muted);
                    return Tuple.Create(level,muted != 0);
                });
            } finally { audio.Release(); }
        }
    }
}
