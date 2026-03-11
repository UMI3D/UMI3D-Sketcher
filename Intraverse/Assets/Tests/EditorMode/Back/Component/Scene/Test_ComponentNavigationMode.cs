using Intraverse.Back.Component.Scene;
using Moq;
using NUnit.Framework;
using umi3d.common;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.Tests.Back.Component.Scene
{
    [TestOf(typeof(ComponentNavigationMode))]
    public class Test_ComponentNavigationMode : AbstractIntraverseBackTester
    {
        #region Fields

        private Mock<IUMI3DEnvironmentManager> environmentManagerMock;

        private UMI3DAsyncProperty<NavigationMode> objectStartNavigationMode;

        private UMI3DAsyncProperty<float> objectOmniscientNearPlane;

        private UMI3DAsyncProperty<float> objectOmniscientFarPlane;

        private UMI3DAsyncProperty<float> objectOmniscientFOV;

        private UMI3DAsyncProperty<float> objectOmniscientDistance;

        private UMI3DAsyncProperty<float> objectOmniscientFlyingSpeed;

        private UMI3DAsyncProperty<Vector2> objectOmniscientCameraLimit;

        private UMI3DAsyncProperty<Vector2> objectOmniscientCameraZoomMinMaxLimit;

        private UMI3DAsyncProperty<float> objectOmniscientZoomSpeed;

        private UMI3DAsyncProperty<BoundsDto> objectOmniscientBounds;

        #endregion

        public override void Setup()
        {
            base.Setup();
            this.environmentManagerMock = new();
            this.objectStartNavigationMode = new(0, 0, NavigationMode.Default);
            this.environmentManagerMock.Setup(env => env.objectStartNavigationMode).Returns(this.objectStartNavigationMode);
            this.objectOmniscientNearPlane = new(0, 0, 0);
            this.environmentManagerMock.Setup(env => env.objectOmniscientNearPlane).Returns(this.objectOmniscientNearPlane);
            this.objectOmniscientFarPlane = new(0, 0, 0);
            this.environmentManagerMock.Setup(env => env.objectOmniscientFarPlane).Returns(this.objectOmniscientFarPlane);
            this.objectOmniscientFOV = new(0, 0, 0);
            this.environmentManagerMock.Setup(env => env.objectOmniscientFOV).Returns(this.objectOmniscientFOV);
            this.objectOmniscientDistance = new(0, 0, 0);
            this.environmentManagerMock.Setup(env => env.objectOmniscientDistance).Returns(this.objectOmniscientDistance);
            this.objectOmniscientFlyingSpeed = new(0, 0, 0);
            this.environmentManagerMock.Setup(env => env.objectOmniscientFlyingSpeed).Returns(this.objectOmniscientFlyingSpeed);
            this.objectOmniscientCameraLimit = new(0, 0, Vector2.zero);
            this.environmentManagerMock.Setup(env => env.objectOmniscientCameraLimit).Returns(this.objectOmniscientCameraLimit);
            this.objectOmniscientCameraZoomMinMaxLimit = new(0, 0, Vector2.zero);
            this.environmentManagerMock.Setup(env => env.objectOmniscientCameraZoomMinMaxLimit).Returns(this.objectOmniscientCameraZoomMinMaxLimit);
            this.objectOmniscientZoomSpeed = new(0, 0, 0);
            this.environmentManagerMock.Setup(env => env.objectOmniscientZoomSpeed).Returns(this.objectOmniscientZoomSpeed);
            this.objectOmniscientBounds = new(0, UMI3DPropertyKeys.OmniscientBounds, new BoundsDto());
            this.environmentManagerMock.Setup(env => env.objectOmniscientBounds).Returns(this.objectOmniscientBounds);
        }

        #region Omniscient View

        [Test]
        public void SetProperty_OmniscientViewEnable_True()
        {
            // GIVEN
            ComponentNavigationMode nav = new(this.loggerMock.Object, this.environmentManagerMock.Object, this.serverMock.Object);

            // WHEN
            nav.OmniscientViewEnable = true;

            // THEN
            Assert.IsTrue(nav.OmniscientViewEnable);
            this.serverMock.Verify(server => server.DispatchTransaction(It.IsAny<Transaction>()), Times.Once());
        }

        [Test]
        public void SetProperty_OmniscientViewEnable_False()
        {
            // GIVEN
            ComponentNavigationMode nav = new(this.loggerMock.Object, this.environmentManagerMock.Object, this.serverMock.Object);

            // WHEN
            nav.OmniscientViewEnable = false;

            // THEN
            Assert.IsFalse(nav.OmniscientViewEnable);
            Assert.IsFalse(nav.DefaultOmniscientView);
            this.serverMock.Verify(server => server.DispatchTransaction(It.IsAny<Transaction>()), Times.Never());
        }

        [Test]
        public void SetProperty_DefaultOmniscientView_True()
        {
            // GIVEN
            ComponentNavigationMode nav = new(this.loggerMock.Object, this.environmentManagerMock.Object, this.serverMock.Object);

            // WHEN
            nav.DefaultOmniscientView = true;

            // THEN
            Assert.IsTrue(nav.DefaultOmniscientView);
            Assert.AreEqual(umi3d.common.NavigationMode.Omniscient, this.objectStartNavigationMode.GetValue());
            this.serverMock.Verify(server => server.DispatchTransaction(It.IsAny<Transaction>()), Times.Never());
        }

        [Test]
        public void SetProperty_DefaultOmniscientView_False()
        {
            // GIVEN
            ComponentNavigationMode nav = new(this.loggerMock.Object, this.environmentManagerMock.Object, this.serverMock.Object);

            // WHEN
            nav.DefaultOmniscientView = false;

            // THEN
            Assert.IsFalse(nav.DefaultOmniscientView);
            Assert.AreEqual(umi3d.common.NavigationMode.Default, this.objectStartNavigationMode.GetValue());
            this.serverMock.Verify(server => server.DispatchTransaction(It.IsAny<Transaction>()), Times.Never());
        }

        #endregion

        #region Omniscient User Parameter

        // OmniscientCameraAngleLimit
        [Test]
        public void SetProperty_OmniscientCameraAngleLimit_Valid()
        {
            // GIVEN
            ComponentNavigationMode nav = new(this.loggerMock.Object, this.environmentManagerMock.Object, this.serverMock.Object);

            Vector2 angle = new(50, 50);

            // WHEN 
            nav.OmniscientCameraAngleLimit = angle;

            // THEN 
            Assert.AreEqual(angle, nav.OmniscientCameraAngleLimit);
            Assert.AreEqual(angle, this.objectOmniscientCameraLimit.GetValue());
            this.serverMock.Verify(server => server.DispatchTransaction(It.IsAny<Transaction>()), Times.Never());
        }

        [Test]
        public void SetProperty_OmniscientCameraAngleLimit_OutOfBounds()
        {
            // GIVEN
            ComponentNavigationMode nav = new(this.loggerMock.Object, this.environmentManagerMock.Object, this.serverMock.Object);

            Vector2 angle = new(-120, 120);

            // WHEN 
            nav.OmniscientCameraAngleLimit = angle;

            // THEN 
            Vector2 expected = new(ComponentNavigationMode.MIN_ANGLE, ComponentNavigationMode.MAX_ANGLE);
            Assert.AreEqual(expected, nav.OmniscientCameraAngleLimit);
            Assert.AreEqual(expected, this.objectOmniscientCameraLimit.GetValue());
            this.serverMock.Verify(server => server.DispatchTransaction(It.IsAny<Transaction>()), Times.Never());
        }

        // OmniscientCameraZoomMinMaxLimit
        [Test]
        public void SetProperty_OmniscientCameraZoomMinMaxLimit_Valid()
        {
            // GIVEN
            ComponentNavigationMode nav = new(this.loggerMock.Object, this.environmentManagerMock.Object, this.serverMock.Object);

            Vector2 angle = new(20, 100);

            // WHEN 
            nav.OmniscientCameraZoomMinMaxLimit = angle;

            // THEN 
            Assert.AreEqual(angle, nav.OmniscientCameraZoomMinMaxLimit);
            Assert.AreEqual(angle, this.objectOmniscientCameraZoomMinMaxLimit.GetValue());
            this.serverMock.Verify(server => server.DispatchTransaction(It.IsAny<Transaction>()), Times.Never());
        }

        [Test]
        public void SetProperty_OmniscientCameraZoomMinMaxLimit_OutOfBounds()
        {
            // GIVEN
            ComponentNavigationMode nav = new(this.loggerMock.Object, this.environmentManagerMock.Object, this.serverMock.Object);

            Vector2 zoom = new(-10000, 10000);

            // WHEN 
            nav.OmniscientCameraZoomMinMaxLimit = zoom;

            // THEN 
            Vector2 expected = new();
            expected = new(Mathf.Clamp(expected.x, ComponentNavigationMode.MIN_ZOOM, nav.OmniscientCameraZoomMinMaxLimit.y), ComponentNavigationMode.MAX_ZOOM);
            expected = new(expected.x, Mathf.Clamp(expected.y, nav.OmniscientCameraZoomMinMaxLimit.x, ComponentNavigationMode.MAX_ZOOM));
            Assert.AreEqual(expected, nav.OmniscientCameraZoomMinMaxLimit);
            Assert.AreEqual(expected, this.objectOmniscientCameraZoomMinMaxLimit.GetValue());

            this.serverMock.Verify(server => server.DispatchTransaction(It.IsAny<Transaction>()), Times.Never());
        }
        // OmniscientZoomSpeed
        [Test]
        public void SetProperty_OmniscientZoomSpeed_Valid()
        {
            // GIVEN
            ComponentNavigationMode nav = new(this.loggerMock.Object, this.environmentManagerMock.Object, this.serverMock.Object);

            float speed = 10;

            // WHEN 
            nav.OmniscientZoomSpeed = speed;

            // THEN 
            Assert.AreEqual(speed, nav.OmniscientZoomSpeed);
            Assert.AreEqual(speed, this.objectOmniscientZoomSpeed.GetValue());
            this.serverMock.Verify(server => server.DispatchTransaction(It.IsAny<Transaction>()), Times.Never());
        }

        [Test]
        public void SetProperty_OmniscientZoomSpeed_VOutOfBounds()
        {
            // GIVEN
            ComponentNavigationMode nav = new(this.loggerMock.Object, this.environmentManagerMock.Object, this.serverMock.Object);

            float speed = 1000;

            // WHEN 
            nav.OmniscientZoomSpeed = speed;

            // THEN 
            Assert.AreEqual(ComponentNavigationMode.MAX_ZOOM_SPEED, nav.OmniscientZoomSpeed);
            Assert.AreEqual(ComponentNavigationMode.MAX_ZOOM_SPEED, this.objectOmniscientZoomSpeed.GetValue());
            this.serverMock.Verify(server => server.DispatchTransaction(It.IsAny<Transaction>()), Times.Never());

            // WHEN 
            this.serverMock.Reset();
            nav.OmniscientZoomSpeed = -speed;

            // THEN 
            Assert.AreEqual(ComponentNavigationMode.MIN_ZOOM_SPEED, nav.OmniscientZoomSpeed);
            Assert.AreEqual(ComponentNavigationMode.MIN_ZOOM_SPEED, this.objectOmniscientZoomSpeed.GetValue());
            this.serverMock.Verify(server => server.DispatchTransaction(It.IsAny<Transaction>()), Times.Never());
        }

        // OmniscientDistance
        [Test]
        public void SetProperty_OmniscientDistance_Valid()
        {
            // GIVEN
            ComponentNavigationMode nav = new(this.loggerMock.Object, this.environmentManagerMock.Object, this.serverMock.Object);

            float distance = 10;

            // WHEN 
            nav.OmniscientDistance = distance;

            // THEN 
            Assert.AreEqual(distance, nav.OmniscientDistance);
            Assert.AreEqual(distance, this.objectOmniscientDistance.GetValue());
            this.serverMock.Verify(server => server.DispatchTransaction(It.IsAny<Transaction>()), Times.Never());
        }

        // OmniscientCameraFOV
        [Test]
        public void SetProperty_OmniscientCameraFOV_Valid()
        {
            // GIVEN
            ComponentNavigationMode nav = new(this.loggerMock.Object, this.environmentManagerMock.Object, this.serverMock.Object);

            float fov = 10;

            // WHEN 
            nav.OmniscientCameraFOV = fov;

            // THEN 
            Assert.AreEqual(fov, nav.OmniscientCameraFOV);
            Assert.AreEqual(fov, this.objectOmniscientFOV.GetValue());
            this.serverMock.Verify(server => server.DispatchTransaction(It.IsAny<Transaction>()), Times.Never());
        }

        [Test]
        public void SetProperty_OmniscientCameraFOV_VOutOfBounds()
        {
            // GIVEN
            ComponentNavigationMode nav = new(this.loggerMock.Object, this.environmentManagerMock.Object, this.serverMock.Object);

            float fov = 100;

            // WHEN 
            nav.OmniscientCameraFOV = fov;

            // THEN 
            Assert.AreEqual(ComponentNavigationMode.MAX_FOV, nav.OmniscientCameraFOV);
            Assert.AreEqual(ComponentNavigationMode.MAX_FOV, this.objectOmniscientFOV.GetValue());
            this.serverMock.Verify(server => server.DispatchTransaction(It.IsAny<Transaction>()), Times.Never());

            // WHEN 
            this.serverMock.Reset();
            nav.OmniscientCameraFOV = -fov;

            // THEN 
            Assert.AreEqual(ComponentNavigationMode.MIN_FOV, nav.OmniscientCameraFOV);
            Assert.AreEqual(ComponentNavigationMode.MIN_FOV, this.objectOmniscientFOV.GetValue());
            this.serverMock.Verify(server => server.DispatchTransaction(It.IsAny<Transaction>()), Times.Never());
        }

        // OmniscientCameraNearPLanes
        [Test]
        public void SetProperty_OmniscientCameraNearPLanes_Valid()
        {
            // GIVEN
            ComponentNavigationMode nav = new(this.loggerMock.Object, this.environmentManagerMock.Object, this.serverMock.Object);

            float nearPlanes = 10;

            // WHEN 
            nav.OmniscientCameraNearPLanes = nearPlanes;

            // THEN 
            Assert.AreEqual(nearPlanes, nav.OmniscientCameraNearPLanes);
            Assert.AreEqual(nearPlanes, this.objectOmniscientNearPlane.GetValue());
            this.serverMock.Verify(server => server.DispatchTransaction(It.IsAny<Transaction>()), Times.Never());
        }

        [Test]
        public void SetProperty_OmniscientCameraNearPLanes_VOutOfBounds()
        {
            // GIVEN
            ComponentNavigationMode nav = new(this.loggerMock.Object, this.environmentManagerMock.Object, this.serverMock.Object);

            float nearPlanes = 10000;

            // WHEN 
            nav.OmniscientCameraNearPLanes = nearPlanes;

            // THEN 
            Assert.AreEqual(ComponentNavigationMode.MAX_NEAR_PLANES, nav.OmniscientCameraNearPLanes);
            Assert.AreEqual(ComponentNavigationMode.MAX_NEAR_PLANES, this.objectOmniscientNearPlane.GetValue());
            this.serverMock.Verify(server => server.DispatchTransaction(It.IsAny<Transaction>()), Times.Never());

            // WHEN 
            this.serverMock.Reset();
            nav.OmniscientCameraNearPLanes = -nearPlanes;

            // THEN 
            Assert.AreEqual(ComponentNavigationMode.MIN_NEAR_PLANES, nav.OmniscientCameraNearPLanes);
            Assert.AreEqual(ComponentNavigationMode.MIN_NEAR_PLANES, this.objectOmniscientNearPlane.GetValue());
            this.serverMock.Verify(server => server.DispatchTransaction(It.IsAny<Transaction>()), Times.Never());
        }

        // OmniscientCameraFarPLanes
        [Test]
        public void SetProperty_OmniscientCameraFarPLanes_Valid()
        {
            // GIVEN
            ComponentNavigationMode nav = new(this.loggerMock.Object, this.environmentManagerMock.Object, this.serverMock.Object);

            float farPlanes = 10;

            // WHEN 
            nav.OmniscientCameraFarPLanes = farPlanes;

            // THEN 
            Assert.AreEqual(farPlanes, nav.OmniscientCameraFarPLanes);
            Assert.AreEqual(farPlanes, this.objectOmniscientFarPlane.GetValue());
            this.serverMock.Verify(server => server.DispatchTransaction(It.IsAny<Transaction>()), Times.Never());
        }

        [Test]
        public void SetProperty_OmniscientCameraFarPLanes_VOutOfBounds()
        {
            // GIVEN
            ComponentNavigationMode nav = new(this.loggerMock.Object, this.environmentManagerMock.Object, this.serverMock.Object);

            float farPlanes = 100000;

            // WHEN 
            nav.OmniscientCameraFarPLanes = farPlanes;

            // THEN 
            Assert.AreEqual(ComponentNavigationMode.MAX_FAR_PLANES, nav.OmniscientCameraFarPLanes);
            Assert.AreEqual(ComponentNavigationMode.MAX_FAR_PLANES, this.objectOmniscientFarPlane.GetValue());
            this.serverMock.Verify(server => server.DispatchTransaction(It.IsAny<Transaction>()), Times.Never());

            // WHEN 
            this.serverMock.Reset();
            nav.OmniscientCameraFarPLanes = -farPlanes;

            // THEN 
            Assert.AreEqual(ComponentNavigationMode.MIN_FAR_PLANES, nav.OmniscientCameraFarPLanes);
            Assert.AreEqual(ComponentNavigationMode.MIN_FAR_PLANES, this.objectOmniscientFarPlane.GetValue());
            this.serverMock.Verify(server => server.DispatchTransaction(It.IsAny<Transaction>()), Times.Never());
        }

        // OmniscientFlyingSpeed
        [Test]
        public void SetProperty_OmniscientFlyingSpeed_Valid()
        {
            // GIVEN
            ComponentNavigationMode nav = new(this.loggerMock.Object, this.environmentManagerMock.Object, this.serverMock.Object);

            float speed = 10;

            // WHEN 
            nav.OmniscientFlyingSpeed = speed;

            // THEN 
            Assert.AreEqual(speed, nav.OmniscientFlyingSpeed);
            Assert.AreEqual(speed, this.objectOmniscientFlyingSpeed.GetValue());
            this.serverMock.Verify(server => server.DispatchTransaction(It.IsAny<Transaction>()), Times.Never());
        }

        [Test]
        public void SetProperty_OmniscientFlyingSpeed_VOutOfBounds()
        {
            // GIVEN
            ComponentNavigationMode nav = new(this.loggerMock.Object, this.environmentManagerMock.Object, this.serverMock.Object);

            float speed = 1000;

            // WHEN 
            nav.OmniscientFlyingSpeed = speed;

            // THEN 
            Assert.AreEqual(ComponentNavigationMode.MAX_FLYING_SPEED, nav.OmniscientFlyingSpeed);
            Assert.AreEqual(ComponentNavigationMode.MAX_FLYING_SPEED, this.objectOmniscientFlyingSpeed.GetValue());
            this.serverMock.Verify(server => server.DispatchTransaction(It.IsAny<Transaction>()), Times.Never());

            // WHEN 
            this.serverMock.Reset();
            nav.OmniscientFlyingSpeed = -speed;

            // THEN 
            Assert.AreEqual(ComponentNavigationMode.MIN_FLYING_SPEED, nav.OmniscientFlyingSpeed);
            Assert.AreEqual(ComponentNavigationMode.MIN_FLYING_SPEED, this.objectOmniscientFlyingSpeed.GetValue());
            this.serverMock.Verify(server => server.DispatchTransaction(It.IsAny<Transaction>()), Times.Never());
        }

        #endregion

        #region Omniscient Bounding Box

        // BoundingBoxFinalSize
        [Test]
        public void SetProperty_BoundingBoxSize_Valid()
        {
            // GIVEN
            ComponentNavigationMode nav = new(this.loggerMock.Object, this.environmentManagerMock.Object, this.serverMock.Object);
            nav.OmniscientViewEnable = true;

            Vector3 boxSize = new(5, 5, 5);

            // WHEN 
            nav.BoundingBoxSize = boxSize;

            // THEN 
            Assert.AreEqual(boxSize, nav.BoundingBoxSize);
            this.serverMock.Verify(server => server.DispatchTransaction(It.Is<Transaction>(t => CheckTransaction(t, nav))), Times.Never());
        }

        [Test]
        public void SetProperty_BoundingBoxSize_VOutOfBounds()
        {
            // GIVEN
            ComponentNavigationMode nav = new(this.loggerMock.Object, this.environmentManagerMock.Object, this.serverMock.Object);
            nav.OmniscientViewEnable = true;

            Vector3 boxExtent = new(100000, 100000, 100000);

            // WHEN 
            nav.BoundingBoxSize = boxExtent;

            // THEN 
            Vector3 expected = new(ComponentNavigationMode.DEFAULT_BOX_SIZE_MAX, ComponentNavigationMode.DEFAULT_BOX_SIZE_MAX, ComponentNavigationMode.DEFAULT_BOX_SIZE_MAX);
            Assert.AreEqual(expected, nav.BoundingBoxSize);
            this.serverMock.Verify(server => server.DispatchTransaction(It.Is<Transaction>(t => CheckTransaction(t, nav))), Times.Never());

            // WHEN 
            this.serverMock.Reset();
            nav.BoundingBoxSize = -boxExtent;

            // THEN 
            Vector3 expectedMin = new(ComponentNavigationMode.DEFAULT_BOX_SIZE_MIN, ComponentNavigationMode.DEFAULT_BOX_SIZE_MIN, ComponentNavigationMode.DEFAULT_BOX_SIZE_MIN);
            Assert.AreEqual(expectedMin, nav.BoundingBoxSize);
            Assert.AreEqual(Vector3.Scale(expectedMin, nav.boundingBoxSize), this.objectOmniscientBounds.GetValue().size.Struct());
            this.serverMock.Verify(server => server.DispatchTransaction(It.Is<Transaction>(t => CheckTransaction(t, nav))), Times.Once());
        }

        // OmniscientBoundingBoxCenter
        [Test]
        public void SetProperty_BoundingBoxCenter_Valid()
        {
            // GIVEN
            ComponentNavigationMode nav = new(this.loggerMock.Object, this.environmentManagerMock.Object, this.serverMock.Object);
            nav.OmniscientViewEnable = true;

            Vector3 center = new(5, 5, 5);

            // WHEN 
            nav.BoundingBoxCenter = center;

            // THEN 
            Assert.AreEqual(center, nav.BoundingBoxCenter);
            Assert.AreEqual(center, this.objectOmniscientBounds.GetValue().center.Struct());
            this.serverMock.Verify(server => server.DispatchTransaction(It.IsAny<Transaction>()), Times.Exactly(2));
        }

        #endregion

        private bool CheckTransaction(Transaction trans, ComponentNavigationMode nav)
        {
            if (trans == null) { return false; }

            if (!trans.reliable) { return false; }

            if (trans.Count() != 1) { return false; }

            if (trans[0] is not SetEntityProperty setEntityProperty) { return false; }

            if (setEntityProperty.property != UMI3DPropertyKeys.OmniscientBounds) { return false; }

            if (setEntityProperty.value is not BoundsDto dto) { return false; }

            Vector3 expectedCenter = nav.BoundingBoxCenter;
            Vector3 expectedSize = Vector3.Scale(nav.BoundingBoxSize, nav.boundingBoxSize);
            if (dto.center.Struct() != expectedCenter) { return false; }

            if (dto.size.Struct() != expectedSize) { return false; }

            return true;
        }
    }
}

