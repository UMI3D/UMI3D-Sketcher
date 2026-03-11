using Intraverse.EventModule.Common;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace Common
{
    [TestOf(typeof(IntraverseEvent))]
    public class Test_IntraverseEvent
    {
        [Test]
        public void Construct()
        {
            // GIVEN
            string name = "event";
            Action<List<object>> send = (_) => { };
            List<(Type, string)> awaitedValues = new(){
                (typeof(int), "value1"),
                (typeof(string), "value2")
            };
            bool canBeDeletedByUser = false;
            bool canBeModifiedByUser = false;

            // WHEN
            IntraverseEvent ev = new(name, send, awaitedValues, canBeDeletedByUser, canBeModifiedByUser) { Id = 12 };

            // THEN
            Assert.AreEqual(name, ev.Name);
            Assert.AreEqual(awaitedValues, ev.awaitedValues);
            Assert.AreEqual(canBeDeletedByUser, ev.canBeDeletedByUser);
            Assert.AreEqual(canBeModifiedByUser, ev.canBeModifiedByUser);

            string toString = ev.ToString();
            StringAssert.Contains(name, toString);
            StringAssert.Contains("12", toString);
        }

        [Test]
        public void ContentEquals_Equals()
        {
            string name = "event";
            Action<List<object>> send = (_) => { };
            List<(Type, string)> awaitedValues = new(){
                (typeof(int), "value1"),
                (typeof(string), "value2")
            };
            bool canBeDeletedByUser = false;
            bool canBeModifiedByUser = false;
            IntraverseEvent ev = new(name, send, awaitedValues, canBeDeletedByUser, canBeModifiedByUser);

            // WHEN
            Assert.IsTrue(ev.ContentEquals(new IntraverseEvent(name, send, awaitedValues, canBeDeletedByUser, canBeModifiedByUser)));
        }

        [Test]
        public void ContentEquals_DifferentName()
        {
            string name1 = "event", name2 = "event2";
            Action<List<object>> send = (_) => { };
            List<(Type, string)> awaitedValues = new(){
                (typeof(int), "value1"),
                (typeof(string), "value2")
            };
            bool canBeDeletedByUser = false;
            bool canBeModifiedByUser = false;
            IntraverseEvent ev = new(name1, send, awaitedValues, canBeDeletedByUser, canBeModifiedByUser);

            // WHEN
            Assert.IsFalse(ev.ContentEquals(new IntraverseEvent(name2, send, awaitedValues, canBeDeletedByUser, canBeModifiedByUser)));
        }

        [Test]
        public void ContentEquals_DifferentAwaitedValuesCount()
        {
            string name1 = "event";
            Action<List<object>> send = (_) => { };
            List<(Type, string)> awaitedValues = new(){
                (typeof(int), "value1"),
                (typeof(string), "value2")
            };
            bool canBeDeletedByUser = false;
            bool canBeModifiedByUser = false;
            IntraverseEvent ev = new(name1, send, awaitedValues, canBeDeletedByUser, canBeModifiedByUser);

            // WHEN
            Assert.IsFalse(ev.ContentEquals(new IntraverseEvent(name1, send, new(), canBeDeletedByUser, canBeModifiedByUser)));
        }

        [Test]
        public void ContentEquals_DifferentAwaitedValuesContentType()
        {
            string name1 = "event";
            Action<List<object>> send = (_) => { };
            List<(Type, string)> awaitedValues1 = new(){
                (typeof(int), "value1"),
                (typeof(string), "value2")
            };
            List<(Type, string)> awaitedValues2 = new(){
                (typeof(float), "value1"),
                (typeof(string), "value2")
            };
            bool canBeDeletedByUser = false;
            bool canBeModifiedByUser = false;
            IntraverseEvent ev = new(name1, send, awaitedValues1, canBeDeletedByUser, canBeModifiedByUser);

            // WHEN
            Assert.IsFalse(ev.ContentEquals(new IntraverseEvent(name1, send, awaitedValues2, canBeDeletedByUser, canBeModifiedByUser)));
        }

        [Test]
        public void ContentEquals_DifferentAwaitedValuesContentName()
        {
            string name1 = "event";
            Action<List<object>> send = (_) => { };
            List<(Type, string)> awaitedValues1 = new(){
                (typeof(int), "value1"),
                (typeof(string), "value2")
            };
            List<(Type, string)> awaitedValues2 = new(){
                (typeof(int), "value1"),
                (typeof(string), "value3")
            };
            bool canBeDeletedByUser = false;
            bool canBeModifiedByUser = false;
            IntraverseEvent ev = new(name1, send, awaitedValues1, canBeDeletedByUser, canBeModifiedByUser);

            // WHEN
            Assert.IsFalse(ev.ContentEquals(new IntraverseEvent(name1, send, awaitedValues2, canBeDeletedByUser, canBeModifiedByUser)));
        }

        [Test]
        public void Send()
        {
            bool trigger = false;
            Action<List<object>> send = (parameters) =>
            {
                trigger = true;
            };
            IntraverseEvent ev = new("event", send, new(), true, true);

            // WHEN
            ev.Send(new());

            // THEN
            Assert.IsTrue(trigger);
        }

        [Test]
        public void Send_Exception()
        {
            Action<List<object>> send = (parameters) =>
            {
                throw new Exception("Test exception");
            };
            IntraverseEvent ev = new("event", send, new(), true, true);

            // WHEN
            UnityEngine.TestTools.LogAssert.Expect(UnityEngine.LogType.Exception, "Exception: Test exception");
            TestDelegate action = () => ev.Send(new());

            // THEN
            Assert.DoesNotThrow(action);
            UnityEngine.TestTools.LogAssert.NoUnexpectedReceived();
        }
    }
}
