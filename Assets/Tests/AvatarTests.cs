using NUnit.Framework;
using UnityEngine;
using ObjectConnector;
using Manager;
using Avatar = ObjectConnector.Avatar;

namespace Tests{
    
[TestFixture]
public class AvatarTests
{
    private GameObject avatarGO;
    private Avatar avatar;
    private SpriteRenderer sr;
    private Sprite front, back, left, right;

    private class MockGameLogicManager : GameLogicManager
    {

        protected void Awake()
        {
            typeof(GameLogicManager)
                .GetProperty("Instance", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public)
                ?.SetValue(null, this);
        }
    }

    [SetUp]
    public void Setup()
    {
        // GameLogicManager mock
        var glmGO = new GameObject("MockGLM");
        glmGO.AddComponent<MockGameLogicManager>();

        // Avatar setup
        avatarGO = new GameObject("Avatar");
        sr = avatarGO.AddComponent<SpriteRenderer>();
        avatar = avatarGO.AddComponent<Avatar>();

        // Assign test sprites
        front = Sprite.Create(Texture2D.blackTexture, new Rect(0, 0, 4, 4), Vector2.zero);
        back  = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), Vector2.zero);
        left  = Sprite.Create(Texture2D.grayTexture, new Rect(0, 0, 4, 4), Vector2.zero);
        right = Sprite.Create(Texture2D.redTexture, new Rect(0, 0, 4, 4), Vector2.zero);

        avatar.GetType().GetField("frontSprite", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(avatar, front);
        avatar.GetType().GetField("backSprite",  System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(avatar, back);
        avatar.GetType().GetField("leftSprite",  System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(avatar, left);
        avatar.GetType().GetField("rightSprite", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(avatar, right);
    }

    [Test]
    public void T030_RegistersItselfWithGameLogicManager()
    {
        // The avatar should have been registered on Awake()
        var glm = GameLogicManager.Instance;
        var avatarField = typeof(GameLogicManager)
            .GetField("_avatar", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        var registeredAvatar = avatarField?.GetValue(glm) as Transform;
        Assert.AreEqual(avatarGO.transform, registeredAvatar);
    }

    [Test]
    public void T031_SpriteRenderer_IsInitializedInAwake()
    {
        var srField = typeof(Avatar).GetField("_spriteRenderer", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var val = srField?.GetValue(avatar) as SpriteRenderer;
        Assert.IsNotNull(val);
    }

    [Test]
    public void T032_RenderFace_SetsFrontSprite()
    {
        avatar.RenderFace(Face.Front);
        Assert.AreEqual(front, sr.sprite);
    }

    [Test]
    public void T033_RenderFace_SetsBackSprite()
    {
        avatar.RenderFace(Face.Back);
        Assert.AreEqual(back, sr.sprite);
    }

    [Test]
    public void T034_RenderFace_SetsLeftSprite()
    {
        avatar.RenderFace(Face.Left);
        Assert.AreEqual(left, sr.sprite);
    }

    [Test]
    public void T035_RenderFace_SetsRightSprite()
    {
        avatar.RenderFace(Face.Right);
        Assert.AreEqual(right, sr.sprite);
    }

    [Test]
    public void T036_RenderFace_DoesNothingIfSpriteRendererMissing()
    {
        // Remove renderer
        GameObject.DestroyImmediate(sr);
        Assert.DoesNotThrow(() => avatar.RenderFace(Face.Front));
    }
}}