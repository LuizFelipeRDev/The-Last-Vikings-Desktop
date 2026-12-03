using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Media;

namespace SEngine.Content;

public class ContentLoaderEntry
{
	private ContentManager ref_contentmanager;

	private string FullPath;

	private ContentType Contenttype;

	private SongContainer ref_ThisSong;

	private TextureContainer ref_ThisTexture;

	private SoundEffectContainer ref_soundeffect;

	private ContentLoadScheduler.Del_LoadComplete TryNextLoadDelegate;

	public ContentLoaderEntry(ContentManager _ref_contentmanager, string _FullPath, ref SongContainer _ref_ThisSong)
	{
		ref_contentmanager = _ref_contentmanager;
		FullPath = _FullPath;
		Contenttype = ContentType._Song;
		ref_ThisSong = _ref_ThisSong;
	}

	public ContentLoaderEntry(ContentManager _ref_contentmanager, string _FullPath, ref TextureContainer _ref_ThisTexture)
	{
		ref_contentmanager = _ref_contentmanager;
		FullPath = _FullPath;
		Contenttype = ContentType._Texture2D;
		ref_ThisTexture = _ref_ThisTexture;
	}

	public ContentLoaderEntry(ContentManager _ref_contentmanager, string _FullPath, ref SoundEffectContainer _ref_soundeffect)
	{
		ref_contentmanager = _ref_contentmanager;
		FullPath = _FullPath;
		Contenttype = ContentType._SoundEffect;
		ref_soundeffect = _ref_soundeffect;
	}

	public void DoLoad(ContentLoadScheduler.Del_LoadComplete TryNextLoadDelegate)
	{
		switch (Contenttype)
		{
		case ContentType._Song:
			ref_ThisSong.song = ref_contentmanager.Load<Song>(FullPath);
			break;
		case ContentType._SoundEffect:
			ref_soundeffect.soundeffect = ref_contentmanager.Load<SoundEffect>(FullPath);
			break;
		case ContentType._Texture2D:
			ref_ThisTexture.ThisTexture = ref_contentmanager.Load<Texture2D>(FullPath);
			break;
		}
		TryNextLoadDelegate();
	}
}
