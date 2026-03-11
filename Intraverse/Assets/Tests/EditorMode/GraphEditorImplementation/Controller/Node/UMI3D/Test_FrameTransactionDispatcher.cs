using Intraverse.GraphEditor.Controller.Node.Umi3d;
using NUnit.Framework;
using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d
{
    [TestOf(typeof(FrameTransactionDispatcher))]
    public class Test_FrameTransactionDispatcher
    {
        private ITransactionDispatcher transactionDispatcher;

        private GameObject go;

        [SetUp]
        public void Setup()
        {
            this.go = new GameObject();
            this.transactionDispatcher = this.go.AddComponent<FrameTransactionDispatcher>();
        }

        [TearDown]
        public void TearDown()
        {
            GameObject.DestroyImmediate(this.go);
        }

        /// <summary>
        /// GIVEN : a FrameTransactionDispatcher
        /// 
        /// WHEN : An operation is sent to the dispatcher.
        /// 
        /// THEN : the dispatcher has one operation.
        /// </summary>
        [Test]
        public void Add_SingleOperation()
        {
            this.transactionDispatcher.AddIfNotNull(new SetEntityProperty(), true);

            Assert.AreEqual(1, (this.transactionDispatcher as FrameTransactionDispatcher).Count);
        }

        /// <summary>
        /// GIVEN : a FrameTransactionDispatcher
        /// 
        /// WHEN : An null operation is sent to the dispatcher.
        /// 
        /// THEN : the dispatcher hasn't any operation.
        /// </summary>
        [Test]
        public void Add_SingleOperation_Null()
        {
            this.transactionDispatcher.AddIfNotNull((Operation)null, true);

            Assert.AreEqual(0, (this.transactionDispatcher as FrameTransactionDispatcher).Count);
        }

        /// <summary>
        /// GIVEN : a FrameTransactionDispatcher
        /// 
        /// WHEN : An list of two operations is sent to the dispatcher.
        /// 
        /// THEN : the dispatcher has two operation.
        /// </summary>
        [Test]
        public void Add_SeveralOperations()
        {
            this.transactionDispatcher.AddIfNotNull(new List<Operation>() { new SetEntityProperty(), new SetEntityProperty() }, true);

            Assert.AreEqual(2, (this.transactionDispatcher as FrameTransactionDispatcher).Count);
        }

        /// <summary>
        /// GIVEN : a FrameTransactionDispatcher
        /// 
        /// WHEN : An null list of operations is sent to the dispatcher.
        /// 
        /// THEN : the dispatcher hasn't any operation.
        /// </summary>
        [Test]
        public void Add_SeveralOperations_Null()
        {
            this.transactionDispatcher.AddIfNotNull((List<Operation>)null, true);

            Assert.AreEqual(0, (this.transactionDispatcher as FrameTransactionDispatcher).Count);
        }

        /// <summary>
        /// GIVEN : a FrameTransactionDispatcher
        /// 
        /// WHEN : A reliable operation is sent to the dispatcher.
        /// 
        /// THEN : the dispatcher has a reliable transaction.
        /// </summary>
        [Test]
        public void Add_SingleOperation_Reliable()
        {
            this.transactionDispatcher.AddIfNotNull(new SetEntityProperty(), true);

            Assert.IsTrue((this.transactionDispatcher as FrameTransactionDispatcher).Reliable);
        }

        /// <summary>
        /// GIVEN : a FrameTransactionDispatcher
        /// 
        /// WHEN : A reliable operation an a non reliable operation are sent to the dispatcher.
        /// 
        /// THEN : the dispatcher has a reliable transaction.
        /// </summary>
        [Test]
        public void Add_SingleOperations_Reliable()
        {
            this.transactionDispatcher.AddIfNotNull(new SetEntityProperty(), true);
            this.transactionDispatcher.AddIfNotNull(new SetEntityProperty(), false);

            Assert.IsTrue((this.transactionDispatcher as FrameTransactionDispatcher).Reliable);
        }

        /// <summary>
        /// GIVEN : a FrameTransactionDispatcher
        /// 
        /// WHEN : A non reliable operation is sent to the dispatcher.
        /// 
        /// THEN : the dispatcher has a non reliable transaction.
        /// </summary>
        [Test]
        public void Add_SingleOperation_NotReliable()
        {
            this.transactionDispatcher.AddIfNotNull(new SetEntityProperty(), false);

            Assert.IsFalse((this.transactionDispatcher as FrameTransactionDispatcher).Reliable);
        }

        /// <summary>
        /// GIVEN : a FrameTransactionDispatcher
        /// 
        /// WHEN : A list of reliable operations and a a list of non reliable operations are sent to the dispatcher.
        /// 
        /// THEN : the dispatcher has a reliable transaction.
        /// </summary>
        [Test]
        public void Add_SeveralOperations_Reliable()
        {
            this.transactionDispatcher.AddIfNotNull(new List<Operation>() { new SetEntityProperty(), new SetEntityProperty() }, true);
            this.transactionDispatcher.AddIfNotNull(new List<Operation>() { new SetEntityProperty(), new SetEntityProperty() }, false);

            Assert.IsTrue((this.transactionDispatcher as FrameTransactionDispatcher).Reliable);
        }

        /// <summary>
        /// GIVEN : a FrameTransactionDispatcher
        /// 
        /// WHEN : An operation is sent to the dispatcher. The dispatcher sends its operations
        /// 
        /// THEN : the dispatcher hasn't any operation left.
        /// </summary>
        [Test]
        public void Send_SingleOperation()
        {
            this.transactionDispatcher.AddIfNotNull(new SetEntityProperty(), true);

            (this.transactionDispatcher as FrameTransactionDispatcher).ForceSend();

            Assert.AreEqual(0, (this.transactionDispatcher as FrameTransactionDispatcher).Count);
        }

        /// <summary>
        /// GIVEN : a FrameTransactionDispatcher
        /// 
        /// WHEN : A list of operations is sent to the dispatcher. The dispatcher sends its operations
        /// 
        /// THEN : the dispatcher hasn't any operation left.
        /// </summary>
        [Test]
        public void Send_SeveralOperations()
        {
            this.transactionDispatcher.AddIfNotNull(new List<Operation>() { new SetEntityProperty(), new SetEntityProperty() }, true);

            (this.transactionDispatcher as FrameTransactionDispatcher).ForceSend();

            Assert.AreEqual(0, (this.transactionDispatcher as FrameTransactionDispatcher).Count);
        }

        [Test]
        public void Simulate_Send_SeveralFrames()
        {
            this.transactionDispatcher.AddIfNotNull(new List<Operation>() { new SetEntityProperty(), new SetEntityProperty() }, true);

            Assert.AreEqual(2, (this.transactionDispatcher as FrameTransactionDispatcher).Count);
            Assert.IsTrue((this.transactionDispatcher as FrameTransactionDispatcher).Reliable);

            (this.transactionDispatcher as FrameTransactionDispatcher).ForceSend();

            Assert.AreEqual(0, (this.transactionDispatcher as FrameTransactionDispatcher).Count);
            Assert.IsFalse((this.transactionDispatcher as FrameTransactionDispatcher).Reliable);

            this.transactionDispatcher.AddIfNotNull(new SetEntityProperty(), false);
            this.transactionDispatcher.AddIfNotNull(new List<Operation>() { new SetEntityProperty(), new SetEntityProperty() }, false);

            Assert.AreEqual(3, (this.transactionDispatcher as FrameTransactionDispatcher).Count);
            Assert.IsFalse((this.transactionDispatcher as FrameTransactionDispatcher).Reliable);

            (this.transactionDispatcher as FrameTransactionDispatcher).ForceSend();

            Assert.AreEqual(0, (this.transactionDispatcher as FrameTransactionDispatcher).Count);
            Assert.IsFalse((this.transactionDispatcher as FrameTransactionDispatcher).Reliable);
        }
    }
}