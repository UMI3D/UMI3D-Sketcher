#if UNITY_REFERENCES
using DigitalTwinMaker;
using Intraverse.Back.Component;
using Intraverse.Common.Commands.Component;
using Intraverse.Common.GenericUIElement;
using Moq;
using NUnit.Framework;

namespace Intraverse.Tests.Back.Component
{
    public class Test_GenericComponentAttributes
    {
        private Mock<IIntraverseLogger> loggerMock;

        [SetUp]
        public void SetUp()
        {
            this.loggerMock = new Mock<IIntraverseLogger>();
        }

        /// <summary>
        /// WHEN : create a default generic component
        /// 
        /// THEN : component description must describe it a deletable.
        /// </summary>
        [Test]
        public void DeletableComponentDescription()
        {
            DeletableComponent component = new(this.loggerMock.Object);

            var message = component.GetInformation() as InformationGenericComponentMessage;

            Assert.IsNotNull(message);
            Assert.IsTrue(message.canBeDeleted);
        }

        /// <summary>
        /// WHEN : create a default generic component with NonDeletable attribute
        /// 
        /// THEN : component description must describe it a non deletable.
        /// </summary>
        [Test]
        public void NonDeletableComponentDescription()
        {
            NonDeletableComponent component = new(this.loggerMock.Object);

            var message = component.GetInformation() as InformationGenericComponentMessage;

            Assert.IsNotNull(message);
            Assert.IsFalse(message.canBeDeleted);
        }

        #region Properties

        [Test]
        public void PropertyLabel()
        {
            TestComponentPropertyLabel component = new(this.loggerMock.Object);

            var message = component.GetInformation() as InformationGenericComponentMessage;

            Assert.IsNotNull(message);
            Assert.AreEqual(2, message.properties.Count);
            Assert.AreEqual("PropertyWithoutLabel", message.properties[nameof(TestComponentPropertyLabel.PropertyWithoutLabel)].Label);
            Assert.AreEqual("Property With Label", message.properties[nameof(TestComponentPropertyLabel.PropertyWithLabel)].Label);
        }

        /// <summary>
        /// WHEN : a component with two public properties but the second one with HideProperty attribute.
        /// 
        /// THEN : component description has only one property and its PublicProperty.
        /// </summary>
        [Test]
        public void PublicPropertyHidden()
        {
            TestComponentHideProperty component = new(this.loggerMock.Object);

            var message = component.GetInformation() as InformationGenericComponentMessage;

            Assert.IsNotNull(message);
            Assert.AreEqual(1, message.properties.Count);
            Assert.AreEqual("PublicProperty", message.properties[nameof(TestComponentHideProperty.PublicProperty)].Name);
        }

        /// <summary>
        /// WHEN : a component with two private properties but the second one with DisplayProperty attribute.
        /// 
        /// THEN : component description has only one property and its DisplayedPrivateProperty.
        /// </summary>
        [Test]
        public void PrivatePropertyDisplayed()
        {
            TestComponentDisplayProperty component = new(this.loggerMock.Object);

            var message = component.GetInformation() as InformationGenericComponentMessage;

            Assert.IsNotNull(message);
            Assert.AreEqual(1, message.properties.Count);
            Assert.AreEqual("DisplayedPrivateProperty", message.properties["DisplayedPrivateProperty"].Name);
        }

        /// <summary>
        /// WHEN : a component with two properties but the second one with ReadOnlyProperty attribute.
        /// 
        /// THEN : component description has only two properties and but the second one is readonly.
        /// </summary>
        [Test]
        public void ReadOnlyProperty()
        {
            TestComponentReadOnlyProperty component = new(this.loggerMock.Object);

            var message = component.GetInformation() as InformationGenericComponentMessage;

            Assert.IsNotNull(message);
            Assert.AreEqual(2, message.properties.Count);
            Assert.IsFalse(message.properties[nameof(TestComponentReadOnlyProperty.PublicProperty)].Metadata.ReadOnly);
            Assert.IsTrue(message.properties[nameof(TestComponentReadOnlyProperty.PublicReadOnlyProperty)].Metadata.ReadOnly);
        }

        /// <summary>
        /// WHEN : a component with two properties but the second one with Filter attribute.
        /// 
        /// THEN : component description has only two properties and but the second one has a "filter test" filter.
        /// </summary>
        [Test]
        public void PropertyFilter()
        {
            TestComponentFilterProperty component = new(this.loggerMock.Object);

            var message = component.GetInformation() as InformationGenericComponentMessage;

            Assert.IsNotNull(message);
            Assert.AreEqual(2, message.properties.Count);
            Assert.AreEqual(string.Empty, message.properties[nameof(TestComponentFilterProperty.PublicProperty)].Metadata.Filter);
            Assert.AreEqual("filter-test", message.properties[nameof(TestComponentFilterProperty.PublicFilterProperty)].Metadata.Filter);
        }

        /// <summary>
        /// WHEN : a component with a string property with PropertyOptions attribute.
        /// 
        /// THEN : component description has one property with a filter to limit its value to "Test", "Foo", "Bar".
        /// </summary>
        [Test]
        public void PropertyOptions()
        {
            TestComponentsStringDropdownProperty component = new(this.loggerMock.Object);

            var message = component.GetInformation() as InformationGenericComponentMessage;

            Assert.IsNotNull(message);
            Assert.AreEqual(1, message.properties.Count);
            Assert.AreEqual(InputFieldFactory.GetOptionsFilter("Test", "Foo", "Bar"), message.properties[nameof(TestComponentsStringDropdownProperty.String)].Metadata.Filter);
        }

        #endregion

        #region Component Layout

        /// <summary>
        /// WHEN : a component with two properties but the second one with DisplayOnCondition attribute.
        /// 
        /// THEN : component description has only two properties and but the second one has a "header" header.
        /// </summary>
        [Test]
        public void PropertyDisplayOnCondition()
        {
            TestComponentDisplayOnConditionProperty component = new(this.loggerMock.Object);

            var message = component.GetInformation() as InformationGenericComponentMessage;

            Assert.IsNotNull(message);
            Assert.AreEqual(2, message.properties.Count);
            Assert.IsNull(message.properties[nameof(TestComponentDisplayOnConditionProperty.Property)].Metadata.DisplayOnCondition);
            Assert.AreEqual("Property", message.properties[nameof(TestComponentDisplayOnConditionProperty.PropertyOnCondition)].Metadata.DisplayOnCondition);
        }

        /// <summary>
        /// WHEN : a component with two properties but the second one with Section attribute.
        /// 
        /// THEN : component description has only two properties and but the second one has a "section" section.
        /// </summary>
        [Test]
        public void PropertySection()
        {
            TestComponentSectionProperty component = new(this.loggerMock.Object);

            var message = component.GetInformation() as InformationGenericComponentMessage;

            Assert.IsNotNull(message);
            Assert.AreEqual(2, message.properties.Count);
            Assert.IsNull(message.properties[nameof(TestComponentSectionProperty.Property)].Metadata.Section);
            Assert.AreEqual("section", message.properties[nameof(TestComponentSectionProperty.PropertySection)].Metadata.Section);
        }

        /// <summary>
        /// WHEN : a component with two properties but the second one with Header attribute.
        /// 
        /// THEN : component description has only two properties and but the second one has a "header" header.
        /// </summary>
        [Test]
        public void PropertyHeader()
        {
            TestComponentHeaderProperty component = new(this.loggerMock.Object);

            var message = component.GetInformation() as InformationGenericComponentMessage;

            Assert.IsNotNull(message);
            Assert.AreEqual(2, message.properties.Count);
            Assert.IsNull(message.properties[nameof(TestComponentHeaderProperty.Property)].Metadata.Header);
            Assert.AreEqual("header", message.properties[nameof(TestComponentHeaderProperty.PropertyHeader)].Metadata.Header);
        }

        #endregion

        #region Methods

        /// <summary>
        /// WHEN : a component with a method with ComponentAction attribute
        /// 
        /// THEN : the component description must have an action registered.
        /// </summary>
        [Test]
        public void ComponentWithAction()
        {
            TestComponentWithAction component = new(this.loggerMock.Object);

            var message = component.GetInformation() as InformationGenericComponentMessage;

            Assert.IsNotNull(message);
            Assert.AreEqual(2, message.actions.Count);
            Assert.IsTrue(message.actions.ContainsKey(nameof(TestComponentWithAction.Do)));
            Assert.AreEqual(TestComponentWithAction.ACTION_NAME, message.actions[nameof(TestComponentWithAction.Do)]);
            Assert.IsTrue(message.actions.ContainsKey("DoPrivate"));
            Assert.AreEqual(TestComponentWithAction.ACTION_NAME, message.actions["DoPrivate"]);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), true), Times.Once);
        }

        #endregion

        #region Test Components

        private class DeletableComponent : AbstractGenericComponent
        {
            public DeletableComponent(IIntraverseLogger logger) : base(logger)
            {
            }
        }

        [NonDeletable]
        private class NonDeletableComponent : AbstractGenericComponent
        {
            public NonDeletableComponent(IIntraverseLogger logger) : base(logger)
            {
            }
        }

        private class TestComponentPropertyLabel : AbstractGenericComponent
        {
            public float PropertyWithoutLabel { get; set; }

            [PropertyLabel("Property With Label")]
            public float PropertyWithLabel { get; set; }

            public TestComponentPropertyLabel(IIntraverseLogger logger) : base(logger)
            {
            }
        }

        private class TestComponentHideProperty : AbstractGenericComponent
        {
            public float PublicProperty { get; set; }

            [HideProperty]
            public float PublicPropertyHidden { get; set; }

            public TestComponentHideProperty(IIntraverseLogger logger) : base(logger)
            {
            }
        }

        private class TestComponentDisplayProperty : AbstractGenericComponent
        {
            private float PrivateProperty { get; set; }

            [DisplayProperty]
            private float DisplayedPrivateProperty { get; set; }

            public TestComponentDisplayProperty(IIntraverseLogger logger) : base(logger)
            {
            }
        }

        private class TestComponentReadOnlyProperty : AbstractGenericComponent
        {
            public float PublicProperty { get; set; }

            [ReadOnlyProperty]
            public float PublicReadOnlyProperty { get; set; }

            public TestComponentReadOnlyProperty(IIntraverseLogger logger) : base(logger)
            {
            }
        }

        private class TestComponentFilterProperty : AbstractGenericComponent
        {
            public float PublicProperty { get; set; }

            [PropertyFilter("filter-test")]
            public float PublicFilterProperty { get; set; }

            public TestComponentFilterProperty(IIntraverseLogger logger) : base(logger)
            {
            }
        }

        private class TestComponentSectionProperty : AbstractGenericComponent
        {
            public float Property { get; set; }

            [PropertySection("section")]
            public float PropertySection { get; set; }

            public TestComponentSectionProperty(IIntraverseLogger logger) : base(logger)
            {
            }
        }

        private class TestComponentHeaderProperty : AbstractGenericComponent
        {
            public float Property { get; set; }

            [PropertyHeader("header")]
            public float PropertyHeader { get; set; }

            public TestComponentHeaderProperty(IIntraverseLogger logger) : base(logger)
            {
            }
        }

        private class TestComponentDisplayOnConditionProperty : AbstractGenericComponent
        {
            public bool Property { get; set; }

            [DisplayOnCondition("Property")]
            public float PropertyOnCondition { get; set; }

            public TestComponentDisplayOnConditionProperty(IIntraverseLogger logger) : base(logger)
            {
            }
        }

        private class TestComponentsStringDropdownProperty : AbstractGenericComponent
        {
            [PropertyOptions("Test", "Foo", "Bar")]
            public string String { get; set; } = "Test";

            public TestComponentsStringDropdownProperty(IIntraverseLogger logger) : base(logger)
            {
            }
        }

        private class TestComponentWithAction : AbstractGenericComponent
        {
            public const string ACTION_NAME = "Action";

            public TestComponentWithAction(IIntraverseLogger logger) : base(logger)
            {
            }

            [ComponentAction(ACTION_NAME)]
            public void Do() => this.logger.Log("DO");

            [ComponentAction(ACTION_NAME)]
            private void DoPrivate() => this.logger.Log("DO");

            [ComponentAction("Non Valid")]
            public void NonValidAction(int _) { }

            public void SimpleMethod() { }
        }

        #endregion
    }
}
#endif