using DigitalTwinMaker.Scene;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using umi3d.common;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.Tests.Back.Component.UMI3DUtility
{
    [TestOf(typeof(ComponentText))]
    public class Test_ComponentText : AbstractIntraverseBackTester
    {
        #region Setup

        private TwinAsset asset;

        private UIText text;

        private UIImage image;

        private GameObject go;

        [SetUp]
        public override void Setup()
        {
            base.Setup();

            this.go = new();
            this.asset = this.go.AddComponent<TwinAsset>();

            GameObject imageGo = new();
            this.image = imageGo.AddComponent<UIImage>();

            GameObject textGo = new();
            this.text = textGo.AddComponent<UIText>();
        }

        [TearDown]
        public override void TearDown()
        {
            base.TearDown();

            GameObject.DestroyImmediate(this.go);
            GameObject.DestroyImmediate(this.image.gameObject);
            GameObject.DestroyImmediate(this.text.gameObject);
        }

        #endregion

        [Test]
        public void Init()
        {
            // GIVEN
            ComponentText component = new(this.text, this.image, this.serverMock.Object, this.loggerMock.Object);

            // THEN
            Assert.AreEqual(ComponentText.DEFAULT_TEXT, component.Text);
            Assert.AreEqual(ComponentText.DEFAULT_TEXT, component.Umi3dText.Text.GetValue());
            Assert.AreEqual(ComponentText.DEFAULT_TEXT, component.UiText.text);

            int fontSize = ComponentText.DEFAULT_FONT_SIZE * ComponentText.RATIO;
            Assert.AreEqual(ComponentText.DEFAULT_FONT_SIZE, component.FontSize);
            Assert.AreEqual(fontSize, component.Umi3dText.FontSize.GetValue());
            Assert.AreEqual(fontSize, component.UiText.fontSize);

            Assert.IsFalse(component.BestFit);
            Assert.IsFalse(component.Umi3dText.ResizeTextForBestFit.GetValue());
            Assert.IsFalse(component.UiText.resizeTextForBestFit);

            Assert.AreEqual(ComponentText.defaultFontColor, component.FontColor);
            Assert.AreEqual(ComponentText.defaultFontColor, component.Umi3dText.TextColor.GetValue());
            Assert.AreEqual(ComponentText.defaultFontColor, component.UiText.color);

            Assert.AreEqual(ComponentText.DEFAULT_TEXT_ALIGNMENT, component.Alignment);
            Assert.AreEqual(ComponentText.DEFAULT_TEXT_ALIGNMENT, component.Umi3dText.Alignment.GetValue());
            Assert.AreEqual(ComponentText.DEFAULT_TEXT_ALIGNMENT, component.UiText.alignment);

            Assert.AreEqual(ComponentText.DEFAULT_TEXT_STYLE, component.Style);
            Assert.AreEqual(ComponentText.DEFAULT_TEXT_STYLE, component.Umi3dText.FontStyle.GetValue());
            Assert.AreEqual(ComponentText.DEFAULT_TEXT_STYLE, component.UiText.fontStyle);

            Vector2 textSize = Vector2.one * ComponentText.DEFAULT_SIZE * ComponentText.RATIO;
            Assert.AreEqual(Vector2.one * ComponentText.DEFAULT_SIZE, new Vector2(component.Width, component.Height));
            Assert.AreEqual(textSize, component.Umi3dText.SizeDelta.GetValue());
            Assert.AreEqual(textSize, component.TextRect.sizeDelta);

            Vector2 backgroundSize = Vector2.one * (ComponentText.DEFAULT_SIZE + 2 * ComponentText.BACKGROUND_MARGIN) * ComponentText.RATIO;
            Assert.AreEqual(backgroundSize, component.Umi3dBackground.SizeDelta.GetValue());
            Assert.AreEqual(backgroundSize, component.BackgroundRect.sizeDelta);

            Assert.IsFalse(component.UseBackground);
            Assert.IsFalse(component.Umi3dBackground.objectActive.GetValue());
            Assert.IsFalse(component.BackgroundImage.enabled);

            Assert.AreEqual(ComponentText.defaultColor, component.BackgroundColor);
            Assert.AreEqual(ComponentText.defaultColor, component.Umi3dBackground.Color.GetValue());
            Assert.AreEqual(ComponentText.defaultColor, component.BackgroundImage.color);
        }

        #region Set Text

        [Test]
        public void SetText_Valid()
        {
            // GIVEN
            ComponentText component = new(this.text, this.image, this.serverMock.Object, this.loggerMock.Object);

            // THEN
            this.serverMock.Reset();
            string newText = "New text";
            component.Text = newText;

            // THEN
            Assert.AreEqual(newText, component.Text);
            Assert.AreEqual(newText, component.Umi3dText.Text.GetValue());
            Assert.AreEqual(newText, component.UiText.text);

            this.serverMock.Verify(s => s.DispatchTransaction(It.Is<Transaction>(t =>
            t != null
            && t.reliable
            && t.Count() == 1
            && CheckTransaction(t, true, component.Umi3dText.Id(), newText, UMI3DPropertyKeys.Text))), Times.Once());
        }

        #endregion

        #region Set FontSize

        [Test]
        public void SetFontSize_Valid()
        {
            // GIVEN
            ComponentText component = new(this.text, this.image, this.serverMock.Object, this.loggerMock.Object);

            // THEN
            this.serverMock.Reset();
            int newFontSize = 180;
            int realNewFontSize = newFontSize * ComponentText.RATIO;
            component.FontSize = newFontSize;

            // THEN
            Assert.AreEqual(newFontSize, component.FontSize);
            Assert.AreEqual(realNewFontSize, component.Umi3dText.FontSize.GetValue());
            Assert.AreEqual(realNewFontSize, component.UiText.fontSize);

            this.serverMock.Verify(s => s.DispatchTransaction(It.Is<Transaction>(t =>
                t != null
                && t.Count() == 1
                && CheckTransaction(t, true, component.Umi3dText.Id(), realNewFontSize, UMI3DPropertyKeys.FontSize))),
                Times.Once());
        }

        [Test]
        public void SetFontSize_Negative()
        {
            // GIVEN
            ComponentText component = new(this.text, this.image, this.serverMock.Object, this.loggerMock.Object);

            // THEN
            this.serverMock.Reset();
            int newFontSize = -180;
            component.FontSize = newFontSize;

            // THEN
            Assert.AreEqual(0, component.FontSize);
            Assert.AreEqual(0, component.Umi3dText.FontSize.GetValue());
            Assert.AreEqual(0, component.UiText.fontSize);

            this.serverMock.Verify(s => s.DispatchTransaction(It.Is<Transaction>(t =>
                t != null
                && t.Count() == 1
                && CheckTransaction(t, true, component.Umi3dText.Id(), 0, UMI3DPropertyKeys.FontSize))),
                Times.Once());
        }

        #endregion

        #region Set Best Fit

        [Test]
        public void SetBestFit_Valid()
        {
            // GIVEN
            ComponentText component = new(this.text, this.image, this.serverMock.Object, this.loggerMock.Object);

            // THEN
            this.serverMock.Reset();
            component.BestFit = true;

            // THEN
            Assert.IsTrue(component.BestFit);
            Assert.IsTrue(component.Umi3dText.ResizeTextForBestFit.GetValue());
            Assert.IsTrue(component.UiText.resizeTextForBestFit);

            this.serverMock.Verify(s => s.DispatchTransaction(It.Is<Transaction>(t =>
                t != null
                && t.Count() == 1
                && CheckTransaction(t, true, component.Umi3dText.Id(), true, UMI3DPropertyKeys.ResizeTextForBestFit))),
                Times.Once());
        }

        #endregion

        #region Set MinFontSize

        [Test]
        public void SetMinFontSize_Valid()
        {
            // GIVEN
            ComponentText component = new(this.text, this.image, this.serverMock.Object, this.loggerMock.Object);

            // THEN
            this.serverMock.Reset();
            int newMinFontSize = 5;
            int realMinNewFontSize = newMinFontSize * ComponentText.RATIO;
            component.MinFontSize = newMinFontSize;

            // THEN
            Assert.AreEqual(newMinFontSize, component.MinFontSize);
            Assert.AreEqual(realMinNewFontSize, component.Umi3dText.ResizeTextMinSize.GetValue());
            Assert.AreEqual(realMinNewFontSize, component.UiText.resizeTextMinSize);

            this.serverMock.Verify(s => s.DispatchTransaction(It.Is<Transaction>(t =>
                t != null
                && t.Count() == 1
                && CheckTransaction(t, true, component.Umi3dText.Id(), realMinNewFontSize, UMI3DPropertyKeys.ResizeTextMinSize))),
                Times.Once());
        }

        [Test]
        public void SetMinFontSize_Negative()
        {
            // GIVEN
            ComponentText component = new(this.text, this.image, this.serverMock.Object, this.loggerMock.Object);

            // THEN
            this.serverMock.Reset();
            component.MinFontSize = -78;

            // THEN
            Assert.AreEqual(0, component.MinFontSize);
            Assert.AreEqual(0, component.Umi3dText.ResizeTextMinSize.GetValue());
            Assert.AreEqual(0, component.UiText.resizeTextMinSize);

            this.serverMock.Verify(s => s.DispatchTransaction(It.Is<Transaction>(t =>
                t != null
                && t.Count() == 1
                && CheckTransaction(t, true, component.Umi3dText.Id(), 0, UMI3DPropertyKeys.ResizeTextMinSize))),
                Times.Once());
        }

        #endregion

        #region Set MaxFontSize

        [Test]
        public void SetMaxFontSize_Valid()
        {
            // GIVEN
            ComponentText component = new(this.text, this.image, this.serverMock.Object, this.loggerMock.Object);

            // THEN
            this.serverMock.Reset();
            int newMaxFontSize = 50;
            int realMaxNewFontSize = newMaxFontSize * ComponentText.RATIO;
            component.MaxFontSize = newMaxFontSize;

            // THEN
            Assert.AreEqual(newMaxFontSize, component.MaxFontSize);
            Assert.AreEqual(realMaxNewFontSize, component.Umi3dText.ResizeTextMaxSize.GetValue());
            Assert.AreEqual(realMaxNewFontSize, component.UiText.resizeTextMaxSize);

            this.serverMock.Verify(s => s.DispatchTransaction(It.Is<Transaction>(t =>
                t != null
                && t.Count() == 1
                && CheckTransaction(t, true, component.Umi3dText.Id(), realMaxNewFontSize, UMI3DPropertyKeys.ResizeTextMaxSize))),
                Times.Once());
        }

        [Test]
        public void SetMaxFontSize_Negative()
        {
            // GIVEN
            ComponentText component = new(this.text, this.image, this.serverMock.Object, this.loggerMock.Object);

            // THEN
            this.serverMock.Reset();
            component.MaxFontSize = -5;

            // THEN
            Assert.AreEqual(0, component.MaxFontSize);
            Assert.AreEqual(0, component.Umi3dText.ResizeTextMaxSize.GetValue());
            Assert.AreEqual(0, component.UiText.resizeTextMaxSize);

            this.serverMock.Verify(s => s.DispatchTransaction(It.Is<Transaction>(t =>
                t != null
                && t.Count() == 1
                && CheckTransaction(t, true, component.Umi3dText.Id(), 0, UMI3DPropertyKeys.ResizeTextMaxSize))),
                Times.Once());
        }

        #endregion

        #region Set Font Color

        [Test]
        public void SetFontColor_Valid()
        {
            // GIVEN
            ComponentText component = new(this.text, this.image, this.serverMock.Object, this.loggerMock.Object);

            // THEN
            this.serverMock.Reset();
            Color newColor = Color.red;
            component.FontColor = newColor;

            // THEN
            Assert.AreEqual(newColor, component.FontColor);
            Assert.AreEqual(newColor, component.Umi3dText.TextColor.GetValue());
            Assert.AreEqual(newColor, component.UiText.color);

            Predicate<object> comparator = (value) =>
            {
                return value is ColorDto dto && dto.Struct() == newColor;
            };

            this.serverMock.Verify(s => s.DispatchTransaction(It.Is<Transaction>(t =>
            t != null
            && t.reliable
            && t.Count() == 1
            && CheckTransaction(t, true, component.Umi3dText.Id(), comparator, UMI3DPropertyKeys.TextColor))), Times.Once());
        }

        #endregion

        #region Set Alignment

        [Test]
        public void SetText_Alignment()
        {
            // GIVEN
            ComponentText component = new(this.text, this.image, this.serverMock.Object, this.loggerMock.Object);

            // THEN
            this.serverMock.Reset();
            TextAnchor newAlignment = TextAnchor.LowerCenter;
            component.Alignment = newAlignment;

            // THEN
            Assert.AreEqual(newAlignment, component.Alignment);
            Assert.AreEqual(newAlignment, component.Umi3dText.Alignment.GetValue());
            Assert.AreEqual(newAlignment, component.UiText.alignment);

            this.serverMock.Verify(s => s.DispatchTransaction(It.Is<Transaction>(t =>
            t != null
            && t.reliable
            && t.Count() == 1
            && CheckTransaction(t, true, component.Umi3dText.Id(), newAlignment, UMI3DPropertyKeys.Alignement))), Times.Once());
        }

        #endregion

        #region Set Style

        [Test]
        public void SetText_Style()
        {
            // GIVEN
            ComponentText component = new(this.text, this.image, this.serverMock.Object, this.loggerMock.Object);

            // THEN
            this.serverMock.Reset();
            FontStyle newStyle = FontStyle.Bold;
            component.Style = newStyle;

            // THEN
            Assert.AreEqual(newStyle, component.Style);
            Assert.AreEqual(newStyle, component.Umi3dText.FontStyle.GetValue());
            Assert.AreEqual(newStyle, component.UiText.fontStyle);

            this.serverMock.Verify(s => s.DispatchTransaction(It.Is<Transaction>(t =>
            t != null
            && t.reliable
            && t.Count() == 1
            && CheckTransaction(t, true, component.Umi3dText.Id(), newStyle, UMI3DPropertyKeys.FontStyle))), Times.Once());
        }

        #endregion

        #region Set Width && Height

        [Test]
        public void SetWidthHeight_Valid()
        {
            // GIVEN
            ComponentText component = new(this.text, this.image, this.serverMock.Object, this.loggerMock.Object);

            // THEN
            this.serverMock.Reset();
            Vector2 newSize = new(1920, 1080);
            Vector2 realNewSize = new Vector2(1920, 1080) * ComponentText.RATIO;
            component.Width = (int)newSize.x;
            component.Height = (int)newSize.y;

            // THEN
            Assert.AreEqual(newSize, new Vector2(component.Width, component.Height));
            Assert.AreEqual(realNewSize, component.Umi3dText.SizeDelta.GetValue());
            Assert.AreEqual(realNewSize, component.TextRect.sizeDelta);

            Vector2 backgroundSize = new Vector2(1920 + 2 * ComponentText.BACKGROUND_MARGIN, 1080 + 2 * ComponentText.BACKGROUND_MARGIN) * ComponentText.RATIO;
            Assert.AreEqual(backgroundSize, component.Umi3dBackground.SizeDelta.GetValue());
            Assert.AreEqual(backgroundSize, component.BackgroundRect.sizeDelta);

            this.serverMock.Verify(s => s.DispatchTransaction(It.Is<Transaction>(t =>
            t != null
            && t.reliable
            && t.Count() == 2)), Times.Exactly(2));
        }

        #endregion

        #region Set Use Background

        [Test]
        public void SetUseBackground_Valid()
        {
            // GIVEN
            ComponentText component = new(this.text, this.image, this.serverMock.Object, this.loggerMock.Object);

            // THEN
            this.serverMock.Reset();
            component.UseBackground = true;

            // THEN
            Assert.IsTrue(component.UseBackground);
            Assert.IsTrue(component.Umi3dBackground.objectActive.GetValue());
            Assert.IsTrue(component.BackgroundImage.enabled);

            this.serverMock.Verify(s => s.DispatchTransaction(It.Is<Transaction>(t =>
                t != null
                && t.Count() == 1
                && CheckTransaction(t, true, component.Umi3dBackground.Id(), true, UMI3DPropertyKeys.Active))),
                Times.Once());
        }

        #endregion

        #region Set Background Color

        [Test]
        public void SetBackgroundColor_Valid()
        {
            // GIVEN
            ComponentText component = new(this.text, this.image, this.serverMock.Object, this.loggerMock.Object);

            // THEN
            this.serverMock.Reset();
            Color newColor = Color.red;
            component.BackgroundColor = newColor;

            // THEN
            Assert.AreEqual(newColor, component.BackgroundColor);
            Assert.AreEqual(newColor, component.Umi3dBackground.Color.GetValue());
            Assert.AreEqual(newColor, component.BackgroundImage.color);

            Predicate<object> comparator = (value) =>
            {
                return value is ColorDto dto && dto.Struct() == newColor;
            };

            this.serverMock.Verify(s => s.DispatchTransaction(It.Is<Transaction>(t =>
            t != null
            && t.reliable
            && t.Count() == 1
            && CheckTransaction(t, true, component.Umi3dBackground.Id(), comparator, UMI3DPropertyKeys.ImageColor))), Times.Once());
        }

        #endregion

        #region Methods

        [Test]
        public void CompatibilityOldSave()
        {
            // GIVEN
            ComponentText component = new(this.text, this.image, this.serverMock.Object, this.loggerMock.Object);

            InformationTextMessage message = new()
            {
                fontSize = 12,
                fontColor = Color.blue,
                height = 100,
                width = 40,
                text = "Old save"
            };

            // WHEN
            component.ReceiveMessage(message);

            // THEN
            Assert.AreEqual(message.text, component.Text);
            Assert.AreEqual(message.width, component.Width);
            Assert.AreEqual(message.height, component.Height);
            Assert.AreEqual(Color.blue, component.FontColor);
            Assert.AreEqual(message.fontSize, component.FontSize);
        }

        [Test]
        public void SetText_NullUsers()
        {
            // GIVEN
            ComponentText component = new(this.text, this.image, this.serverMock.Object, this.loggerMock.Object);

            string newText = "New Text";

            // WHEN
            List<Operation> ops = component.SetText(newText, null).ToList();

            // THEN
            Assert.AreEqual(newText, component.UiText.text);
            Assert.AreEqual(newText, component.Umi3dText.Text.GetValue());
            Assert.AreNotEqual(newText, component.Text);

            Assert.AreEqual(2, ops.Count);
            SetEntityProperty setEntity = ops[0] as SetEntityProperty;
            Assert.IsNotNull(setEntity);
            Assert.AreEqual(component.Umi3dText.Id(), setEntity.entityId);
            Assert.AreEqual(UMI3DPropertyKeys.Text, setEntity.property);
            Assert.IsNull(ops[1]);
        }

        [Test]
        public void SetText_Users()
        {
            // GIVEN
            ComponentText component = new(this.text, this.image, this.serverMock.Object, this.loggerMock.Object);
            List<UMI3DUser> users = new() { new(), new() };
            string newText = "New Text";

            // WHEN
            List<Operation> ops = component.SetText(newText, users).ToList();

            // THEN
            Assert.AreNotEqual(newText, component.UiText.text);
            Assert.AreNotEqual(newText, component.Text);
            foreach (UMI3DUser u in users)
                Assert.AreEqual(newText, component.Umi3dText.Text.GetValue(u));

            Assert.AreEqual(users.Count, ops.Count);
            for (int i = 0; i < users.Count; i++)
            {
                SetEntityProperty setEntity = ops[i] as SetEntityProperty;
                Assert.IsNotNull(setEntity);
                Assert.AreEqual(component.Umi3dText.Id(), setEntity.entityId);
                Assert.AreEqual(users[i], setEntity.users.First());
                Assert.AreEqual(UMI3DPropertyKeys.Text, setEntity.property);
            }
        }

        #endregion

        private bool CheckTransaction<T>(Transaction transaction, bool reliable, ulong entityId, T value, uint propertyKey)
        {
            if (transaction.reliable != reliable)
                throw new System.Exception($"Transaction reliable error. Expected {reliable} vs {transaction.reliable}");

            if (transaction[0] is not SetEntityProperty setEntity)
                throw new System.Exception($"Operation is not SetEntityProperty {transaction[0]?.GetType()}");
            ;

            if (setEntity.entityId != entityId)
                throw new System.Exception($"SetEntityProperty entityId error. Expected {entityId} vs {setEntity.entityId}");
            if (!EqualityComparer<T>.Default.Equals(value, (T)setEntity.value))
                throw new System.Exception($"SetEntityProperty value error. Expected {value} ({value?.GetType()}) vs {setEntity.value} ({setEntity.value?.GetType()})");

            if (setEntity.property != propertyKey)
                throw new System.Exception($"SetEntityProperty propertyKey error. Expected {propertyKey} vs {setEntity.property}");

            return true;
        }

        private bool CheckTransaction(Transaction transaction, bool reliable, ulong entityId, Predicate<object> comparator, uint propertyKey)
        {
            if (transaction.reliable != reliable)
                throw new System.Exception($"Transaction reliable error. Expected {reliable} vs {transaction.reliable}");

            if (transaction[0] is not SetEntityProperty setEntity)
                throw new System.Exception($"Operation is not SetEntityProperty {transaction[0]?.GetType()}");
            ;

            if (setEntity.entityId != entityId)
                throw new System.Exception($"SetEntityProperty entityId error. Expected {entityId} vs {setEntity.entityId}");

            if (!comparator(setEntity.value))
                throw new System.Exception($"SetEntityProperty value error. Current value {setEntity.value} ({setEntity.value?.GetType()})");

            if (setEntity.property != propertyKey)
                throw new System.Exception($"SetEntityProperty propertyKey error. Expected {propertyKey} vs {setEntity.property}");

            return true;
        }
    }
}
