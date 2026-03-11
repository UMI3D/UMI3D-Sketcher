using Intraverse.Common.Logging;
using Intraverse.EventModule;
using Intraverse.EventModule.Common;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Controller
{
    [TestOf(typeof(IntraverseEventManager))]
    public class Test_IntraverseEventManager
    {
        private IntraverseEventManager eventManager;
        private Mock<IGenericLogger> loggerMock;

        [SetUp]
        public void Setup()
        {
            this.loggerMock = new();
            this.eventManager = new IntraverseEventManager(this.loggerMock.Object);
        }

        #region Clear

        [Test]
        public void Clear()
        {
            // GIVEN
            IntraverseEvent first = this.eventManager.CreateEvent("FirstEvent", true, true);

            // WHEN
            this.eventManager.Clear();
            IntraverseEvent second = this.eventManager.CreateEvent("SecondEvent", true, true);

            // THEN
            Assert.AreEqual(1, this.eventManager.GetEvents().Count());
            Assert.AreEqual(first.Id.Value, second.Id.Value);
        }

        #endregion

        #region Register

        [Test]
        public void Register_With_Id()
        {
            // GIVEN
            IntraverseEvent ev = new("ev", null, new(), true, true);
            bool collectionChanged = false;
            IntraverseEvent evArg = null;
            this.eventManager.OnCollectionChanged += () => collectionChanged = true;
            this.eventManager.OnEventAdded += (e) => evArg = e;

            // WHEN
            this.eventManager.Register(40, ev);

            // THEN
            Assert.IsTrue(ev.Id.HasValue);
            Assert.IsTrue(collectionChanged);
            Assert.AreEqual(ev, evArg);
            Assert.AreEqual(40UL, ev.Id.Value);
            Assert.AreEqual(1, this.eventManager.GetEvents().Count());
        }

        #endregion

        #region Unregister

        [Test]
        public void Unregister()
        {
            // GIVEN
            IntraverseEvent ev = new("ev", null, new(), true, true);
            this.eventManager.Register(40, ev);
            bool collectionChanged = false;
            ulong evIdArg = 0;
            this.eventManager.OnCollectionChanged += () => collectionChanged = true;
            this.eventManager.OnEventRemoved += (e) => evIdArg = e;

            // WHEN
            this.eventManager.Unregister(40);

            // THEN
            Assert.IsTrue(ev.Id.HasValue);
            Assert.IsTrue(collectionChanged);
            Assert.AreEqual(40UL, evIdArg);
            Assert.AreEqual(0, this.eventManager.GetEvents().Count());
        }

        #endregion

        #region GetEvent

        public void GetEvent_Existing_Id()
        {
            // GIVEN
            IntraverseEvent ev = new("ev", null, new(), true, true);
            this.eventManager.Register(40, ev);

            // WHEN
            IntraverseEvent retrievedEvent = this.eventManager.GetEvent(40);

            // THEN
            Assert.AreEqual(ev, retrievedEvent);
        }

        public void GetEvent_Not_Existing_Id()
        {
            // GIVEN

            // WHEN
            IntraverseEvent retrievedEvent = this.eventManager.GetEvent(40);

            // THEN
            Assert.IsNull(retrievedEvent);
        }

        private class CustomEvent : IntraverseEvent
        {
        }

        [Test]
        public void GetEventOfType()
        {
            // GIVEN
            CustomEvent ev = new();
            this.eventManager.Register(40, ev);

            // WHEN
            IEnumerable<CustomEvent> retrievedEvent = this.eventManager.GetEventsOfType<CustomEvent>();

            // THEN
            Assert.AreEqual(1, retrievedEvent.Count());
            Assert.IsNotNull(retrievedEvent.FirstOrDefault());
        }

        #endregion

        #region

        [Test]
        public void CreateEvent()
        {
            // GIVEN
            bool collectionChanged = false;
            IntraverseEvent evArg = null;
            this.eventManager.OnCollectionChanged += () => collectionChanged = true;
            this.eventManager.OnEventAdded += (e) => evArg = e;

            // WHEN
            IntraverseEvent created = this.eventManager.CreateEvent("MyEvent", true, false);

            // THEN
            Assert.IsTrue(created.Id.HasValue);
            Assert.IsTrue(collectionChanged);
            Assert.AreEqual(created, evArg);
            Assert.AreEqual(1, this.eventManager.GetEvents().Count());

            Assert.AreEqual("MyEvent", created.Name);
            Assert.IsTrue(created.canBeDeletedByUser);
            Assert.IsFalse(created.canBeModifiedByUser);
        }

        #endregion

        #region SetEventName

        [Test]
        public void SetEventName_ExistingEvent()
        {
            // GIVEN
            IntraverseEvent created = this.eventManager.CreateEvent("MyEvent", true, true);
            bool collectionChanged = false;
            IntraverseEvent evArg = null;
            this.eventManager.OnCollectionChanged += () => collectionChanged = true;
            this.eventManager.OnEventUpdated += (e) => evArg = e;

            // WHEN
            this.eventManager.SetEventName(created.Id.Value, "NewName");

            // THEN
            Assert.IsTrue(collectionChanged);
            Assert.AreEqual(created, evArg);
            Assert.AreEqual("NewName", evArg.Name);
        }

        [Test]
        public void SetEventName_SameName()
        {
            // GIVEN
            IntraverseEvent created = this.eventManager.CreateEvent("MyEvent", true, true);
            bool collectionChanged = false;
            IntraverseEvent evArg = null;
            this.eventManager.OnCollectionChanged += () => collectionChanged = true;
            this.eventManager.OnEventUpdated += (e) => evArg = e;

            // WHEN
            this.eventManager.SetEventName(created.Id.Value, created.Name);

            // THEN
            Assert.IsFalse(collectionChanged);
            Assert.IsNull(evArg);
        }

        [Test]
        public void SetEventName_CantBeModified()
        {
            // GIVEN
            IntraverseEvent created = this.eventManager.CreateEvent("MyEvent", true, false);
            bool collectionChanged = false;
            IntraverseEvent evArg = null;
            this.eventManager.OnCollectionChanged += () => collectionChanged = true;
            this.eventManager.OnEventUpdated += (e) => evArg = e;

            // WHEN
            this.eventManager.SetEventName(created.Id.Value, "NewEventName");

            // THEN
            Assert.IsFalse(collectionChanged);
            Assert.IsNull(evArg);
            Assert.AreEqual("MyEvent", created.Name);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        [Test]
        public void SetEventName_NotExistingEvent()
        {
            // GIVEN
            bool collectionChanged = false;
            IntraverseEvent evArg = null;
            this.eventManager.OnCollectionChanged += () => collectionChanged = true;
            this.eventManager.OnEventUpdated += (e) => evArg = e;

            // WHEN
            this.eventManager.SetEventName(1, "NewName");

            // THEN
            Assert.IsFalse(collectionChanged);
            Assert.IsNull(evArg);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        #endregion

        #region ForceSetEventName

        [Test]
        public void ForceSetEventName_CantBeModified()
        {
            // GIVEN
            IntraverseEvent created = this.eventManager.CreateEvent("MyEvent", true, false);
            bool collectionChanged = false;
            IntraverseEvent evArg = null;
            this.eventManager.OnCollectionChanged += () => collectionChanged = true;
            this.eventManager.OnEventUpdated += (e) => evArg = e;

            // WHEN
            this.eventManager.ForceSetEventName(created, "NewEventName");

            // THEN
            Assert.IsTrue(collectionChanged);
            Assert.AreEqual(created, evArg);
            Assert.AreEqual("NewEventName", created.Name);
        }

        [Test]
        public void ForceSetEventName_NullEvent()
        {
            // GIVEN
            string name = "NewEventName";
            // WHEN
            this.eventManager.ForceSetEventName(null, name);

            // THEN
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        #endregion

        #region SetEventAwaitedValues

        [Test]
        public void SetEventAwaitedValues_ExistingEvent()
        {
            // GIVEN
            IntraverseEvent created = this.eventManager.CreateEvent("MyEvent", true, true);
            bool collectionChanged = false;
            IntraverseEvent evArg = null;
            this.eventManager.OnCollectionChanged += () => collectionChanged = true;
            this.eventManager.OnEventUpdated += (e) => evArg = e;
            List<(Type, string)> awaitedValues = new()
            {
                (typeof(int), "Score"),
                (typeof(string), "PlayerName")
            };

            // WHEN
            this.eventManager.SetEventAwaitedValues(created.Id.Value, awaitedValues);

            // THEN
            Assert.IsTrue(collectionChanged);
            Assert.AreEqual(created, evArg);
            Assert.AreEqual(awaitedValues, evArg.awaitedValues);
        }

        [Test]
        public void SetEventAwaitedValues_CantBeModified()
        {
            // GIVEN
            IntraverseEvent created = this.eventManager.CreateEvent("MyEvent", true, false);
            bool collectionChanged = false;
            IntraverseEvent evArg = null;
            this.eventManager.OnCollectionChanged += () => collectionChanged = true;
            this.eventManager.OnEventUpdated += (e) => evArg = e;
            List<(Type, string)> awaitedValues = new()
            {
                (typeof(int), "Score"),
                (typeof(string), "PlayerName")
            };

            // WHEN
            this.eventManager.SetEventAwaitedValues(created.Id.Value, awaitedValues);

            // THEN
            Assert.IsFalse(collectionChanged);
            Assert.IsNull(evArg);
            Assert.AreEqual(0, created.awaitedValues.Count);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        [Test]
        public void SetEventAwaitedValues_NotExistingEvent()
        {
            // GIVEN
            bool collectionChanged = false;
            IntraverseEvent evArg = null;
            this.eventManager.OnCollectionChanged += () => collectionChanged = true;
            this.eventManager.OnEventUpdated += (e) => evArg = e;
            List<(Type, string)> awaitedValues = new()
            {
                (typeof(int), "Score"),
                (typeof(string), "PlayerName")
            };

            // WHEN
            this.eventManager.SetEventAwaitedValues(1, awaitedValues);

            // THEN
            Assert.IsFalse(collectionChanged);
            Assert.IsNull(evArg);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        #endregion

        #region ForceSetEventAwaitedValues

        [Test]
        public void ForceSetEventAwaitedValues_CantBeModified()
        {
            // GIVEN
            IntraverseEvent created = this.eventManager.CreateEvent("MyEvent", true, false);
            bool collectionChanged = false;
            IntraverseEvent evArg = null;
            this.eventManager.OnCollectionChanged += () => collectionChanged = true;
            this.eventManager.OnEventUpdated += (e) => evArg = e;
            List<(Type, string)> awaitedValues = new()
            {
                (typeof(int), "Score"),
                (typeof(string), "PlayerName")
            };

            // WHEN
            this.eventManager.ForceSetEventAwaitedValues(created, awaitedValues);

            // THEN
            Assert.IsTrue(collectionChanged);
            Assert.AreEqual(created, evArg);
            Assert.AreEqual(2, created.awaitedValues.Count);
        }

        [Test]
        public void ForceSetEventAwaitedValues_NullEvent()
        {
            // GIVEN
            List<(Type, string)> awaitedValues = new()
            {
                (typeof(int), "Score"),
                (typeof(string), "PlayerName")
            };

            // WHEN
            this.eventManager.ForceSetEventAwaitedValues(null, awaitedValues);

            // THEN
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        #endregion

        #region Delete Event

        [Test]
        public void DeleteEvent_ExistingEvent()
        {
            // GIVEN
            IntraverseEvent created = this.eventManager.CreateEvent("MyEvent", true, true);
            bool collectionChanged = false;
            ulong evIdArg = 0;
            this.eventManager.OnCollectionChanged += () => collectionChanged = true;
            this.eventManager.OnEventRemoved += (e) => evIdArg = e;

            // WHEN
            this.eventManager.DeleteEvent(created.Id.Value);

            // THEN
            Assert.IsTrue(collectionChanged);
            Assert.AreEqual(created.Id.Value, evIdArg);
            Assert.AreEqual(0, this.eventManager.GetEvents().Count());
        }

        [Test]
        public void DeleteEvent_NotExistingEvent()
        {
            // GIVEN
            bool collectionChanged = false;
            ulong evIdArg = 0;
            this.eventManager.OnCollectionChanged += () => collectionChanged = true;
            this.eventManager.OnEventRemoved += (e) => evIdArg = e;

            // WHEN
            this.eventManager.DeleteEvent(1);

            // THEN
            Assert.IsFalse(collectionChanged);
            Assert.AreEqual(0, evIdArg);
            Assert.AreEqual(0, this.eventManager.GetEvents().Count());
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        [Test]
        public void DeleteEvent_NotAllowed()
        {
            // GIVEN
            IntraverseEvent created = this.eventManager.CreateEvent("MyEvent", false, true);
            bool collectionChanged = false;
            ulong evIdArg = 0;
            this.eventManager.OnCollectionChanged += () => collectionChanged = true;
            this.eventManager.OnEventRemoved += (e) => evIdArg = e;

            // WHEN
            this.eventManager.DeleteEvent(created.Id.Value);

            // THEN
            Assert.IsFalse(collectionChanged);
            Assert.AreEqual(0, evIdArg);
            Assert.AreEqual(1, this.eventManager.GetEvents().Count());
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        #endregion

        #region Force Delete Event

        [Test]
        public void ForceDeleteEvent_ExistingEvent()
        {
            // GIVEN
            IntraverseEvent created = this.eventManager.CreateEvent("MyEvent", true, true);
            bool collectionChanged = false;
            ulong evIdArg = 0;
            this.eventManager.OnCollectionChanged += () => collectionChanged = true;
            this.eventManager.OnEventRemoved += (e) => evIdArg = e;

            // WHEN
            this.eventManager.ForceDeleteEvent(created.Id.Value);

            // THEN
            Assert.IsTrue(collectionChanged);
            Assert.AreEqual(created.Id.Value, evIdArg);
            Assert.AreEqual(0, this.eventManager.GetEvents().Count());
        }

        [Test]
        public void ForceDeleteEvent_NotExistingEvent()
        {
            // GIVEN
            bool collectionChanged = false;
            ulong evIdArg = 0;
            this.eventManager.OnCollectionChanged += () => collectionChanged = true;
            this.eventManager.OnEventRemoved += (e) => evIdArg = e;

            // WHEN
            this.eventManager.ForceDeleteEvent(1);

            // THEN
            Assert.IsFalse(collectionChanged);
            Assert.AreEqual(0, evIdArg);
            Assert.AreEqual(0, this.eventManager.GetEvents().Count());
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        [Test]
        public void DeleteEvent_CannotBeDeletedByUser()
        {
            // GIVEN
            IntraverseEvent created = this.eventManager.CreateEvent("MyEvent", false, true);
            bool collectionChanged = false;
            ulong evIdArg = 0;
            this.eventManager.OnCollectionChanged += () => collectionChanged = true;
            this.eventManager.OnEventRemoved += (e) => evIdArg = e;

            // WHEN
            this.eventManager.ForceDeleteEvent(created.Id.Value);

            // THEN
            Assert.IsTrue(collectionChanged);
            Assert.AreEqual(created.Id.Value, evIdArg);
            Assert.AreEqual(0, this.eventManager.GetEvents().Count());
        }

        #endregion

        #region Save and Load

        [Test]
        public void SaveAndLoad()
        {
            // GIVEN
            IntraverseEvent first = this.eventManager.CreateEvent("FirstEvent", true, true);
            IntraverseEvent second = this.eventManager.CreateEvent("SecondEvent", false, true);
            List<(Type, string)> awaitedValues = new()
            {
                (typeof(int), "Score"),
                (typeof(string), "PlayerName")
            };
            this.eventManager.SetEventAwaitedValues(second.Id.Value, awaitedValues);
            IntraverseEvent third = this.eventManager.CreateEvent("SecondEvent", false, true);
            int nbEventsAdded = 0, nbEventsDeleted = 0, nbCollectionChanged = 0;
            this.eventManager.OnEventAdded += (e) => nbEventsAdded++;
            this.eventManager.OnEventRemoved += (e) => nbEventsDeleted++;
            this.eventManager.OnCollectionChanged += () => nbCollectionChanged++;

            // WHEN
            string save = this.eventManager.Save();
            this.eventManager.Load(save);

            // THEN
            Assert.AreEqual(3, this.eventManager.GetEvents().Count());
            Assert.AreEqual(3, nbEventsAdded);
            Assert.AreEqual(3, nbEventsDeleted);
            Assert.AreEqual(6, nbCollectionChanged);

            IntraverseEvent firstCreated = this.eventManager.GetEvent(first.Id.Value);
            Assert.IsNotNull(firstCreated);
            Assert.IsTrue(firstCreated.ContentEquals(first));

            IntraverseEvent secondCreated = this.eventManager.GetEvent(second.Id.Value);
            Assert.IsNotNull(secondCreated);
            Assert.IsTrue(secondCreated.ContentEquals(second));

            IntraverseEvent thirdCreated = this.eventManager.GetEvent(third.Id.Value);
            Assert.IsNotNull(thirdCreated);
            Assert.IsTrue(thirdCreated.ContentEquals(third));
        }

        [Test]
        public void Load_InvalidData()
        {
            // WHEN
            TestDelegate action = () => this.eventManager.Load("InvalidData [ ? #");

            // THEN
            Assert.DoesNotThrow(action);
            Assert.AreEqual(0, this.eventManager.GetEvents().Count());
        }

        #endregion

        #region GetOrCreate_NoArgs

        [Test]
        public void GetOrCreate_NullId()
        {
            // GIVEN
            bool evRaised = false;
            IntraverseEvent ev = this.eventManager.GetOrCreateEvent("Event", 0, true, true);
            ev.OnInvoke += (_) => evRaised = true;

            // WHEN
            ev.Send(new List<object>());

            // THEN
            Assert.IsTrue(evRaised);
            Assert.IsTrue(ev.Id.HasValue);
            Assert.AreEqual("Event", ev.Name);
            Assert.AreEqual(1, this.eventManager.GetEvents().Count());
        }

        [Test]
        public void GetOrCreate_NoArgs_ExistingId()
        {
            // GIVEN
            IntraverseEvent baseEvent = this.eventManager.CreateEvent("Base", true, true);

            bool evRaised = false;
            IntraverseEvent ev = this.eventManager.GetOrCreateEvent("Event", baseEvent.Id.Value, true, true);
            ev.OnInvoke += (_) => evRaised = true;

            // WHEN
            ev.Send(new List<object>());

            // THEN
            Assert.IsTrue(evRaised);
            Assert.IsTrue(ev.Id.HasValue);
            Assert.AreEqual(baseEvent, ev);
            Assert.AreEqual("Event", ev.Name);
            Assert.AreEqual(1, this.eventManager.GetEvents().Count());
        }

        #endregion

        #region GetOrCreate_UnityEvent_NoArgs

        [Test]
        public void GetOrCreate_UnityEvent_NoArgs_NullId()
        {
            // GIVEN
            UnityEngine.Events.UnityEvent unityEv = new();
            bool evRaised = false;
            IntraverseEvent ev = this.eventManager.GetOrCreateEvent("Event", unityEv, 0, true, true);
            ev.OnInvoke += (_) => evRaised = true;

            // WHEN
            unityEv.Invoke();

            // THEN
            Assert.IsTrue(evRaised);
            Assert.IsTrue(ev.Id.HasValue);
            Assert.AreEqual("Event", ev.Name);
            Assert.AreEqual(1, this.eventManager.GetEvents().Count());
        }

        [Test]
        public void GetOrCreate_UnityEvent_NoArgs_ExistingId()
        {
            // GIVEN
            IntraverseEvent baseEvent = this.eventManager.CreateEvent("Base", true, true);

            UnityEngine.Events.UnityEvent unityEv = new();
            bool evRaised = false;
            IntraverseEvent ev = this.eventManager.GetOrCreateEvent("Event", unityEv, baseEvent.Id.Value, false, false);
            ev.OnInvoke += (_) => evRaised = true;

            // WHEN
            unityEv.Invoke();

            // THEN
            Assert.IsTrue(evRaised);
            Assert.IsTrue(ev.Id.HasValue);
            Assert.AreEqual(ev, baseEvent);
            Assert.AreEqual("Event", ev.Name);
            Assert.AreEqual(1, this.eventManager.GetEvents().Count());
        }

        [Test]
        public void ForceCreateEvent_UnityEvent_NoArgs()
        {
            // GIVEN
            UnityEngine.Events.UnityEvent unityEv = new();
            bool evRaised = false;
            IntraverseEvent ev = this.eventManager.ForceCreateEvent("Event", unityEv, 12, true, true);
            ev.OnInvoke += (_) => evRaised = true;

            // WHEN
            unityEv.Invoke();

            // THEN
            Assert.IsTrue(evRaised);
            Assert.IsTrue(ev.Id.HasValue);
            Assert.AreEqual("Event", ev.Name);
            Assert.AreEqual(12, ev.Id);
            Assert.AreEqual(ev, this.eventManager.GetEvent(12));
            Assert.AreEqual(1, this.eventManager.GetEvents().Count());
        }

        #endregion

        #region GetOrCreate_UnityEvent_OneArgs

        [Test]
        public void GetOrCreate_UnityEvent_NoArgs_OneArgs()
        {
            // GIVEN
            UnityEngine.Events.UnityEvent<string> unityEv = new();
            bool evRaised = false;
            List<object> args = null;
            IntraverseEvent ev = this.eventManager.GetOrCreateEvent("Event", unityEv, 0, "String", true, true);
            ev.OnInvoke += (o) => { evRaised = true; args = o; };

            // WHEN
            unityEv.Invoke("Args");

            // THEN
            Assert.IsTrue(evRaised);
            Assert.IsTrue(ev.Id.HasValue);
            Assert.AreEqual("Event", ev.Name);
            Assert.AreEqual(1, ev.awaitedValues.Count);
            Assert.AreEqual((typeof(String), "String"), ev.awaitedValues.First());
            Assert.IsNotNull(args);
            Assert.AreEqual("Args", args.First());
            Assert.AreEqual(1, this.eventManager.GetEvents().Count());
        }

        [Test]
        public void GetOrCreate_UnityEvent_OneArgs_ExistingId()
        {
            // GIVEN
            IntraverseEvent baseEvent = this.eventManager.CreateEvent("Base", true, true);

            UnityEngine.Events.UnityEvent<string> unityEv = new();
            bool evRaised = false;
            List<object> args = null;
            IntraverseEvent ev = this.eventManager.GetOrCreateEvent("Event", unityEv, baseEvent.Id.Value, "String", true, true);
            ev.OnInvoke += (o) => { evRaised = true; args = o; };

            // WHEN
            unityEv.Invoke("Args");

            // THEN
            Assert.IsTrue(evRaised);
            Assert.IsTrue(ev.Id.HasValue);
            Assert.AreEqual(ev, baseEvent);
            Assert.AreEqual("Event", ev.Name);
            Assert.AreEqual(1, ev.awaitedValues.Count);
            Assert.AreEqual((typeof(string), "String"), ev.awaitedValues.First());
            Assert.IsNotNull(args);
            Assert.AreEqual("Args", args.First());
            Assert.AreEqual(1, this.eventManager.GetEvents().Count());
        }

        [Test]
        public void ForceCreateEvent_UnityEvent_OneArgs()
        {
            // GIVEN
            // GIVEN
            UnityEngine.Events.UnityEvent<string> unityEv = new();
            bool evRaised = false;
            List<object> args = null;
            IntraverseEvent ev = this.eventManager.ForceCreateEvent("Event", unityEv, 12, "String", true, true);
            ev.OnInvoke += (o) => { evRaised = true; args = o; };

            // WHEN
            unityEv.Invoke("Args");

            // THEN
            Assert.IsTrue(evRaised);
            Assert.IsTrue(ev.Id.HasValue);
            Assert.AreEqual(12, ev.Id.Value);
            Assert.AreEqual("Event", ev.Name);
            Assert.AreEqual(1, ev.awaitedValues.Count);
            Assert.AreEqual((typeof(string), "String"), ev.awaitedValues.First());
            Assert.IsNotNull(args);
            Assert.AreEqual("Args", args.First());
            Assert.AreEqual(1, this.eventManager.GetEvents().Count());
        }

        #endregion

        #region GetOrCreate_UnityEvent_TwoArgs

        [Test]
        public void GetOrCreate_UnityEvent_TwoArgs_OneArgs()
        {
            // GIVEN
            UnityEngine.Events.UnityEvent<string, int> unityEv = new();
            bool evRaised = false;
            List<object> args = null;
            IntraverseEvent ev = this.eventManager.GetOrCreateEvent("Event", unityEv, 0, new string[] { "String", "Int" }, true, true);
            ev.OnInvoke += (o) => { evRaised = true; args = o; };

            // WHEN
            unityEv.Invoke("Args", 2);

            // THEN
            Assert.IsTrue(evRaised);
            Assert.IsTrue(ev.Id.HasValue);
            Assert.AreEqual("Event", ev.Name);
            Assert.AreEqual(2, ev.awaitedValues.Count);
            Assert.AreEqual((typeof(string), "String"), ev.awaitedValues.First());
            Assert.AreEqual((typeof(int), "Int"), ev.awaitedValues.ElementAt(1));
            Assert.IsNotNull(args);
            Assert.AreEqual("Args", args.First());
            Assert.AreEqual(2, args[1]);
            Assert.AreEqual(1, this.eventManager.GetEvents().Count());
        }

        [Test]
        public void GetOrCreate_UnityEvent_TwoArgs_ExistingId()
        {
            // GIVEN
            IntraverseEvent baseEvent = this.eventManager.CreateEvent("Base", true, true);

            UnityEngine.Events.UnityEvent<string, int> unityEv = new();
            bool evRaised = false;
            List<object> args = null;
            IntraverseEvent ev = this.eventManager.GetOrCreateEvent("Event", unityEv, baseEvent.Id.Value, new string[] { "String", "Int" }, true, true);
            ev.OnInvoke += (o) => { evRaised = true; args = o; };

            // WHEN
            unityEv.Invoke("Args", 2);

            // THEN
            Assert.IsTrue(evRaised);
            Assert.IsTrue(ev.Id.HasValue);
            Assert.AreEqual(ev, baseEvent);
            Assert.AreEqual("Event", ev.Name);
            Assert.AreEqual(2, ev.awaitedValues.Count);
            Assert.AreEqual((typeof(string), "String"), ev.awaitedValues.First());
            Assert.AreEqual((typeof(int), "Int"), ev.awaitedValues.ElementAt(1));
            Assert.IsNotNull(args);
            Assert.AreEqual("Args", args.First());
            Assert.AreEqual(2, args[1]);
            Assert.AreEqual(1, this.eventManager.GetEvents().Count());
        }

        [Test]
        public void ForceCreateEvent_UnityEvent_TwoArgs()
        {
            // GIVEN
            UnityEngine.Events.UnityEvent<string, int> unityEv = new();
            bool evRaised = false;
            List<object> args = null;
            IntraverseEvent ev = this.eventManager.ForceCreateEvent("Event", unityEv, 12, new string[] { "String", "Int" }, true, true);
            ev.OnInvoke += (o) => { evRaised = true; args = o; };

            // WHEN
            unityEv.Invoke("Args", 2);

            // THEN
            Assert.IsTrue(evRaised);
            Assert.IsTrue(ev.Id.HasValue);
            Assert.AreEqual(12, ev.Id.Value);
            Assert.AreEqual("Event", ev.Name);
            Assert.AreEqual(2, ev.awaitedValues.Count);
            Assert.AreEqual((typeof(string), "String"), ev.awaitedValues.First());
            Assert.AreEqual((typeof(int), "Int"), ev.awaitedValues.ElementAt(1));
            Assert.IsNotNull(args);
            Assert.AreEqual("Args", args.First());
            Assert.AreEqual(2, args[1]);
            Assert.AreEqual(1, this.eventManager.GetEvents().Count());
        }

        #endregion
    }
}
