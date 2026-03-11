using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Events;

namespace Intraverse.EventModule.Common
{
    [System.Serializable]
    public class IntraverseEvent : IDisposable
    {
        public ulong? Id { get; set; }

        private string name;

        public string Name
        {
            get => this.name;
            set
            {
                if (this.name != value)
                {
                    this.name = value;
                    EventModuleController.Controller.NotifyCollectionChanged();
                }
            }
        }

        [JsonIgnore]
        private bool isDisposed = false;

        [JsonIgnore]
        private Action<List<object>> send;

        [JsonIgnore]
        public List<(Type valueType, string name)> awaitedValues;

        public event Action<List<object>> OnInvoke;

        public IntraverseEvent(string name, Action<List<object>> send, List<(Type, string)> awaitedValues)
        {
            this.name = name;
            this.send = send;
            this.awaitedValues = awaitedValues;

            this.Id = EventModuleController.Controller.Register(this);
        }

        public IntraverseEvent()
        {
            this.name = string.Empty;
            this.send = null;
            this.awaitedValues = new();
        }

        public void Send(List<object> parameters)
        {
            try
            {
                this.send?.Invoke(parameters);
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogException(e);
            }
        }

        public void Called(List<object> parameters) => OnInvoke?.Invoke(parameters);

        public virtual void Dispose()
        {
            if (this.Id.HasValue && !this.isDisposed)
            {
                this.isDisposed = true;
                EventModuleController.Controller.Unregister(this.Id.Value);
            }
        }

        public override string ToString() => $"[{GetType().ToString().Split(".").Last()}] Id : {this.Id}, name : {this.name}";

        #region Creator

        private const string argsErrorMessage = "Event.Create : argsNames must be null or with the same length than event arguments.";

        public static IntraverseEvent GetOrCreate(string name, ulong id = 0) => GetEvent(id, name, null, new());

        public static IntraverseEvent GetOrCreate(string name, UnityEvent unityEvent, ulong id = 0)
        {
            void Send(List<object> _) => unityEvent.Invoke();
            IntraverseEvent n = GetEvent(id, name, Send, new());

            void Register() => n.Called(null);

            unityEvent.AddListener(Register);

            return n;
        }

        public static IntraverseEvent GetOrCreate<T0>(string name, UnityEvent<T0> unityEvent, ulong id = 0, string argName = null)
        {
            void Send(List<object> l)
            {
                var t0 = (T0)l[0];

                unityEvent.Invoke(t0);
            };

            List<(Type, string)> awaitedValues = new() { (typeof(T0), argName ?? "T0") };

            IntraverseEvent n = GetEvent(id, name, Send, awaitedValues);
            unityEvent.AddListener((t0) => n.Called(new() { t0 }));
            return n;
        }

        public static IntraverseEvent GetOrCreate<T0, T1>(string name, UnityEvent<T0, T1> unityEvent, ulong id = 0, string[] argsNames = null)
        {
            UnityEngine.Debug.Assert((argsNames is null) || (argsNames is not null && argsNames.Length == 2), argsErrorMessage);

            void Send(List<object> l)
            {
                var t0 = (T0)l[0];
                var t1 = (T1)l[1];

                unityEvent.Invoke(t0, t1);
            };
            List<(Type, string)> awaitedValues = new() { (typeof(T0), argsNames?[0] ?? "T0"), (typeof(T1), argsNames?[1] ?? "T1") };

            IntraverseEvent n = GetEvent(id, name, Send, awaitedValues);
            unityEvent.AddListener((t0, t1) => n.Called(new() { t0, t1 }));
            return n;
        }

        public static IntraverseEvent GetOrCreate<T0, T1, T2>(string name, UnityEvent<T0, T1, T2> unityEvent, ulong id = 0, string[] argsNames = null)
        {
            UnityEngine.Debug.Assert((argsNames is null) || (argsNames is not null && argsNames.Length == 3), argsErrorMessage);

            void Send(List<object> l)
            {
                var t0 = (T0)l[0];
                var t1 = (T1)l[1];
                var t2 = (T2)l[2];

                unityEvent.Invoke(t0, t1, t2);
            };
            List<(Type, string)> awaitedValues = new() { (typeof(T0), argsNames?[0] ?? "T0"), (typeof(T1), argsNames?[1] ?? "T1"), (typeof(T2), argsNames?[2] ?? "T2") };

            IntraverseEvent n = GetEvent(id, name, Send, awaitedValues);
            unityEvent.AddListener((t0, t1, t2) => n.Called(new() { t0, t1, t2 }));
            return n;
        }

        public static IntraverseEvent GetOrCreate<T0, T1, T2, T3>(string name, UnityEvent<T0, T1, T2, T3> unityEvent, ulong id = 0, string[] argsNames = null)
        {
            UnityEngine.Debug.Assert((argsNames is null) || (argsNames is not null && argsNames.Length == 4), argsErrorMessage);

            void Send(List<object> l)
            {
                var t0 = (T0)l[0];
                var t1 = (T1)l[1];
                var t2 = (T2)l[2];
                var t3 = (T3)l[3];

                unityEvent.Invoke(t0, t1, t2, t3);
            };
            List<(Type, string)> awaitedValues = new() { (typeof(T0), argsNames?[0] ?? "T0"), (typeof(T1), argsNames?[1] ?? "T1"), (typeof(T2), argsNames?[2] ?? "T2"), (typeof(T3), argsNames?[3] ?? "T3") };

            IntraverseEvent n = GetEvent(id, name, Send, awaitedValues);
            unityEvent.AddListener((t0, t1, t2, t3) => n.Called(new() { t0, t1, t2, t3 }));
            return n;
        }

        public static IntraverseEvent GetOrCreate(string name, Action action, Action<Action> attach, ulong id = 0)
        {
            IntraverseEvent n = GetEvent(id, name, (l) => action?.Invoke(), new());
            attach(() => n.Called(null));
            return n;
        }

        public static IntraverseEvent GetOrCreate<T0>(string name, Action<T0> action, Action<Action<T0>> attach, ulong id = 0, string[] argsNames = null)
        {
            UnityEngine.Debug.Assert((argsNames is null) || (argsNames is not null && argsNames.Length == 1), argsErrorMessage);

            void Send(List<object> l)
            {
                var t0 = (T0)l[0];

                action(t0);
            };
            List<(Type, string)> awaitedValues = new() { (typeof(T0), argsNames?[0] ?? "T0") };

            IntraverseEvent n = GetEvent(id, name, Send, awaitedValues);
            attach((t0) => n.Called(new() { t0 }));
            return n;
        }

        public static IntraverseEvent GetOrCreate<T0, T1>(string name, Action<T0, T1> action, Action<Action<T0, T1>> attach, ulong id = 0, string[] argsNames = null)
        {
            UnityEngine.Debug.Assert((argsNames is null) || (argsNames is not null && argsNames.Length == 2), argsErrorMessage);

            void Send(List<object> l)
            {
                var t0 = (T0)l[0];
                var t1 = (T1)l[1];

                action(t0, t1);
            };
            List<(Type, string)> awaitedValues = new() { (typeof(T0), argsNames?[0] ?? "T0"), (typeof(T1), argsNames?[1] ?? "T1") };

            IntraverseEvent n = GetEvent(id, name, Send, awaitedValues);
            attach((t0, t1) => n.Called(new() { t0, t1 }));
            return n;
        }

        public static IntraverseEvent GetOrCreate<T0, T1, T2>(string name, Action<T0, T1, T2> action, Action<Action<T0, T1, T2>> attach, ulong id = 0, string[] argsNames = null)
        {
            UnityEngine.Debug.Assert((argsNames is null) || (argsNames is not null && argsNames.Length == 3), argsErrorMessage);

            void Send(List<object> l)
            {
                var t0 = (T0)l[0];
                var t1 = (T1)l[1];
                var t2 = (T2)l[2];

                action(t0, t1, t2);
            };
            List<(Type, string)> awaitedValues = new() { (typeof(T0), argsNames?[0] ?? "T0"), (typeof(T1), argsNames?[1] ?? "T1"), (typeof(T2), argsNames?[2] ?? "T2") };

            IntraverseEvent n = GetEvent(id, name, Send, awaitedValues);
            attach((t0, t1, t2) => n.Called(new() { t0, t1, t2 }));
            return n;
        }

        public static IntraverseEvent GetOrCreate<T0, T1, T2, T3>(string name, Action<T0, T1, T2, T3> action, Action<Action<T0, T1, T2, T3>> attach, ulong id = 0, string[] argsNames = null)
        {
            UnityEngine.Debug.Assert((argsNames is null) || (argsNames is not null && argsNames.Length == 4), argsErrorMessage);

            void Send(List<object> l)
            {
                var t0 = (T0)l[0];
                var t1 = (T1)l[1];
                var t2 = (T2)l[2];
                var t3 = (T3)l[3];

                action(t0, t1, t2, t3);
            };
            List<(Type, string)> awaitedValues = new() { (typeof(T0), argsNames?[0] ?? "T0"), (typeof(T1), argsNames?[1] ?? "T1"), (typeof(T2), argsNames?[2] ?? "T2"), (typeof(T3), argsNames?[3] ?? "T3") };

            IntraverseEvent n = GetEvent(id, name, Send, awaitedValues);
            attach((t0, t1, t2, t3) => n.Called(new() { t0, t1, t2, t3 }));
            return n;
        }

        public static IntraverseEvent GetOrCreate<T0, T1, T2, T3, T4>(string name, Action<T0, T1, T2, T3, T4> action, Action<Action<T0, T1, T2, T3, T4>> attach, ulong id = 0, string[] argsNames = null)
        {
            UnityEngine.Debug.Assert((argsNames is null) || (argsNames is not null && argsNames.Length == 5), argsErrorMessage);

            void Send(List<object> l)
            {
                var t0 = (T0)l[0];
                var t1 = (T1)l[1];
                var t2 = (T2)l[2];
                var t3 = (T3)l[3];
                var t4 = (T4)l[4];

                action(t0, t1, t2, t3, t4);
            };
            List<(Type, string)> awaitedValues = new() { (typeof(T0), argsNames?[0] ?? "T0"), (typeof(T1), argsNames?[1] ?? "T1"), (typeof(T2), argsNames?[2] ?? "T2"), (typeof(T3), argsNames?[3] ?? "T3"), (typeof(T4), argsNames?[4] ?? "T4")
                                                    };

            IntraverseEvent n = GetEvent(id, name, Send, awaitedValues);
            attach((t0, t1, t2, t3, t4) => n.Called(new() { t0, t1, t2, t3, t4 }));
            return n;
        }

        public static IntraverseEvent GetOrCreate<T0, T1, T2, T3, T4, T5>(string name, Action<T0, T1, T2, T3, T4, T5> action, Action<Action<T0, T1, T2, T3, T4, T5>> attach, ulong id = 0, string[] argsNames = null)
        {
            UnityEngine.Debug.Assert((argsNames is null) || (argsNames is not null && argsNames.Length == 6), argsErrorMessage);

            void Send(List<object> l)
            {
                var t0 = (T0)l[0];
                var t1 = (T1)l[1];
                var t2 = (T2)l[2];
                var t3 = (T3)l[3];
                var t4 = (T4)l[4];
                var t5 = (T5)l[5];

                action(t0, t1, t2, t3, t4, t5);
            };
            List<(Type, string)> awaitedValues = new() { (typeof(T0), argsNames?[0] ?? "T0"), (typeof(T1), argsNames?[1] ?? "T1"), (typeof(T2), argsNames?[2] ?? "T2"), (typeof(T3), argsNames?[3] ?? "T3"), (typeof(T4), argsNames?[4] ?? "T4"),
                                                      (typeof(T5), argsNames?[5] ?? "T5")
                                                    };

            IntraverseEvent n = GetEvent(id, name, Send, awaitedValues);
            attach((t0, t1, t2, t3, t4, t5) => n.Called(new() { t0, t1, t2, t3, t4, t5 }));
            return n;
        }

        public static IntraverseEvent GetOrCreate<T0, T1, T2, T3, T4, T5, T6>(string name, Action<T0, T1, T2, T3, T4, T5, T6> action, Action<Action<T0, T1, T2, T3, T4, T5, T6>> attach, ulong id = 0, string[] argsNames = null)
        {
            UnityEngine.Debug.Assert((argsNames is null) || (argsNames is not null && argsNames.Length == 7), argsErrorMessage);

            void Send(List<object> l)
            {
                var t0 = (T0)l[0];
                var t1 = (T1)l[1];
                var t2 = (T2)l[2];
                var t3 = (T3)l[3];
                var t4 = (T4)l[4];
                var t5 = (T5)l[5];
                var t6 = (T6)l[6];

                action(t0, t1, t2, t3, t4, t5, t6);
            };
            List<(Type, string)> awaitedValues = new() { (typeof(T0), argsNames?[0] ?? "T0"), (typeof(T1), argsNames?[1] ?? "T1"), (typeof(T2), argsNames?[2] ?? "T2"), (typeof(T3), argsNames?[3] ?? "T3"), (typeof(T4), argsNames?[4] ?? "T4"),
                                                      (typeof(T5), argsNames?[5] ?? "T5"), (typeof(T1), argsNames?[6] ?? "T6")
                                                    };
            IntraverseEvent n = GetEvent(id, name, Send, awaitedValues);

            attach((t0, t1, t2, t3, t4, t5, t6) => n.Called(new() { t0, t1, t2, t3, t4, t5, t6 }));
            return n;
        }

        public static IntraverseEvent GetOrCreate<T0, T1, T2, T3, T4, T5, T6, T7>(string name, Action<T0, T1, T2, T3, T4, T5, T6, T7> action, Action<Action<T0, T1, T2, T3, T4, T5, T6, T7>> attach, ulong id = 0, string[] argsNames = null)
        {
            UnityEngine.Debug.Assert((argsNames is null) || (argsNames is not null && argsNames.Length == 8), argsErrorMessage);

            void Send(List<object> l)
            {
                var t0 = (T0)l[0];
                var t1 = (T1)l[1];
                var t2 = (T2)l[2];
                var t3 = (T3)l[3];
                var t4 = (T4)l[4];
                var t5 = (T5)l[5];
                var t6 = (T6)l[6];
                var t7 = (T7)l[7];

                action(t0, t1, t2, t3, t4, t5, t6, t7);
            };
            List<(Type, string)> awaitedValues = new() { (typeof(T0), argsNames?[0] ?? "T0"), (typeof(T1), argsNames?[1] ?? "T1"), (typeof(T2), argsNames?[2] ?? "T2"), (typeof(T3), argsNames?[3] ?? "T3"), (typeof(T4), argsNames?[4] ?? "T4"),
                                                      (typeof(T5), argsNames?[5] ?? "T5"), (typeof(T1), argsNames?[6] ?? "T6"), (typeof(T7), argsNames?[7] ?? "T7")
                                                    };

            IntraverseEvent n = GetEvent(id, name, Send, awaitedValues);
            attach((t0, t1, t2, t3, t4, t5, t6, t7) => n.Called(new() { t0, t1, t2, t3, t4, t5, t6, t7 }));
            return n;
        }

        public static IntraverseEvent GetOrCreate<T0, T1, T2, T3, T4, T5, T6, T7, T8>(string name, Action<T0, T1, T2, T3, T4, T5, T6, T7, T8> action, Action<Action<T0, T1, T2, T3, T4, T5, T6, T7, T8>> attach, ulong id = 0, string[] argsNames = null)
        {
            UnityEngine.Debug.Assert((argsNames is null) || (argsNames is not null && argsNames.Length == 9), argsErrorMessage);

            void Send(List<object> l)
            {
                var t0 = (T0)l[0];
                var t1 = (T1)l[1];
                var t2 = (T2)l[2];
                var t3 = (T3)l[3];
                var t4 = (T4)l[4];
                var t5 = (T5)l[5];
                var t6 = (T6)l[6];
                var t7 = (T7)l[7];
                var t8 = (T8)l[8];

                action(t0, t1, t2, t3, t4, t5, t6, t7, t8);
            };
            List<(Type, string)> awaitedValues = new() { (typeof(T0), argsNames?[0] ?? "T0"), (typeof(T1), argsNames?[1] ?? "T1"), (typeof(T2), argsNames?[2] ?? "T2"), (typeof(T3), argsNames?[3] ?? "T3"), (typeof(T4), argsNames?[4] ?? "T4"),
                                                      (typeof(T5), argsNames?[5] ?? "T5"), (typeof(T1), argsNames?[6] ?? "T6"), (typeof(T7), argsNames?[7] ?? "T7"), (typeof(T8), argsNames?[8] ?? "T8")
                                                    };

            IntraverseEvent n = GetEvent(id, name, Send, awaitedValues);
            attach((t0, t1, t2, t3, t4, t5, t6, t7, t8) => n.Called(new() { t0, t1, t2, t3, t4, t5, t6, t7, t8 }));
            return n;
        }

        public static IntraverseEvent GetOrCreate<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(string name, Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> action, Action<Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>> attach, ulong id = 0, string[] argsNames = null)
        {
            UnityEngine.Debug.Assert((argsNames is null) || (argsNames is not null && argsNames.Length == 10), argsErrorMessage);

            void Send(List<object> l)
            {
                var t0 = (T0)l[0];
                var t1 = (T1)l[1];
                var t2 = (T2)l[2];
                var t3 = (T3)l[3];
                var t4 = (T4)l[4];
                var t5 = (T5)l[5];
                var t6 = (T6)l[6];
                var t7 = (T7)l[7];
                var t8 = (T8)l[8];
                var t9 = (T9)l[9];

                action(t0, t1, t2, t3, t4, t5, t6, t7, t8, t9);
            };
            List<(Type, string)> awaitedValues = new() { (typeof(T0), argsNames?[0] ?? "T0"), (typeof(T1), argsNames?[1] ?? "T1"), (typeof(T2), argsNames?[2] ?? "T2"), (typeof(T3), argsNames?[3] ?? "T3"), (typeof(T4), argsNames?[4] ?? "T4"),
                                                      (typeof(T5), argsNames?[5] ?? "T5"), (typeof(T1), argsNames?[6] ?? "T6"), (typeof(T7), argsNames?[7] ?? "T7"), (typeof(T8), argsNames?[8] ?? "T8"), (typeof(T9), argsNames?[9] ?? "T9")
                                                    };

            IntraverseEvent n = GetEvent(id, name, Send, awaitedValues);
            attach((t0, t1, t2, t3, t4, t5, t6, t7, t8, t9) => n.Called(new() { t0, t1, t2, t3, t4, t5, t6, t7, t8, t9 }));
            return n;
        }

        public static IntraverseEvent GetOrCreate<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(string name, Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> action, Action<Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>> attach, ulong id = 0, string[] argsNames = null)
        {
            UnityEngine.Debug.Assert((argsNames is null) || (argsNames is not null && argsNames.Length == 11), argsErrorMessage);

            void Send(List<object> l)
            {
                var t0 = (T0)l[0];
                var t1 = (T1)l[1];
                var t2 = (T2)l[2];
                var t3 = (T3)l[3];
                var t4 = (T4)l[4];
                var t5 = (T5)l[5];
                var t6 = (T6)l[6];
                var t7 = (T7)l[7];
                var t8 = (T8)l[8];
                var t9 = (T9)l[9];
                var t10 = (T10)l[10];

                action(t0, t1, t2, t3, t4, t5, t6, t7, t8, t9, t10);
            };
            List<(Type, string)> awaitedValues = new() { (typeof(T0), argsNames?[0] ?? "T0"), (typeof(T1), argsNames?[1] ?? "T1"), (typeof(T2), argsNames?[2] ?? "T2"), (typeof(T3), argsNames?[3] ?? "T3"), (typeof(T4), argsNames?[4] ?? "T4"),
                                                      (typeof(T5), argsNames?[5] ?? "T5"), (typeof(T1), argsNames?[6] ?? "T6"), (typeof(T7), argsNames?[7] ?? "T7"), (typeof(T8), argsNames?[8] ?? "T8"), (typeof(T9), argsNames?[9] ?? "T9"),
                                                      (typeof(T10), argsNames?[10] ?? "T10")
                                                    };

            IntraverseEvent n = GetEvent(id, name, Send, awaitedValues);
            attach((t0, t1, t2, t3, t4, t5, t6, t7, t8, t9, t10) => n.Called(new() { t0, t1, t2, t3, t4, t5, t6, t7, t8, t9, t10 }));
            return n;
        }

        public static IntraverseEvent GetOrCreate<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(string name, Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11> action, Action<Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>> attach, ulong id = 0, string[] argsNames = null)
        {
            UnityEngine.Debug.Assert((argsNames is null) || (argsNames is not null && argsNames.Length == 12), argsErrorMessage);

            void Send(List<object> l)
            {
                var t0 = (T0)l[0];
                var t1 = (T1)l[1];
                var t2 = (T2)l[2];
                var t3 = (T3)l[3];
                var t4 = (T4)l[4];
                var t5 = (T5)l[5];
                var t6 = (T6)l[6];
                var t7 = (T7)l[7];
                var t8 = (T8)l[8];
                var t9 = (T9)l[9];
                var t10 = (T10)l[10];
                var t11 = (T11)l[11];

                action(t0, t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11);
            };
            List<(Type, string)> awaitedValues = new() { (typeof(T0), argsNames?[0] ?? "T0"), (typeof(T1), argsNames?[1] ?? "T1"), (typeof(T2), argsNames?[2] ?? "T2"), (typeof(T3), argsNames?[3] ?? "T3"), (typeof(T4), argsNames?[4] ?? "T4"),
                                                      (typeof(T5), argsNames?[5] ?? "T5"), (typeof(T1), argsNames?[6] ?? "T6"), (typeof(T7), argsNames?[7] ?? "T7"), (typeof(T8), argsNames?[8] ?? "T8"), (typeof(T9), argsNames?[9] ?? "T9"),
                                                      (typeof(T10), argsNames?[10] ?? "T10"), (typeof(T11), argsNames?[11] ?? "T11")
                                                    };

            IntraverseEvent n = GetEvent(id, name, Send, awaitedValues);
            attach((t0, t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11) => n.Called(new() { t0, t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11 }));
            return n;
        }

        public static IntraverseEvent GetOrCreate<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(string name, Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12> action, Action<Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>> attach, ulong id = 0, string[] argsNames = null)
        {
            UnityEngine.Debug.Assert((argsNames is null) || (argsNames is not null && argsNames.Length == 13), argsErrorMessage);

            void Send(List<object> l)
            {
                var t0 = (T0)l[0];
                var t1 = (T1)l[1];
                var t2 = (T2)l[2];
                var t3 = (T3)l[3];
                var t4 = (T4)l[4];
                var t5 = (T5)l[5];
                var t6 = (T6)l[6];
                var t7 = (T7)l[7];
                var t8 = (T8)l[8];
                var t9 = (T9)l[9];
                var t10 = (T10)l[10];
                var t11 = (T11)l[11];
                var t12 = (T12)l[12];

                action(t0, t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12);
            };
            List<(Type, string)> awaitedValues = new() { (typeof(T0), argsNames?[0] ?? "T0"), (typeof(T1), argsNames?[1] ?? "T1"), (typeof(T2), argsNames?[2] ?? "T2"), (typeof(T3), argsNames?[3] ?? "T3"), (typeof(T4), argsNames?[4] ?? "T4"),
                                                      (typeof(T5), argsNames?[5] ?? "T5"), (typeof(T1), argsNames?[6] ?? "T6"), (typeof(T7), argsNames?[7] ?? "T7"), (typeof(T8), argsNames?[8] ?? "T8"), (typeof(T9), argsNames?[9] ?? "T9"),
                                                      (typeof(T10), argsNames?[10] ?? "T10"), (typeof(T11), argsNames?[11] ?? "T11"), (typeof(T12), argsNames?[12] ?? "T12")
                                                    };

            IntraverseEvent n = GetEvent(id, name, Send, awaitedValues);
            attach((t0, t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12) => n.Called(new() { t0, t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12 }));
            return n;
        }

        public static IntraverseEvent GetOrCreate<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(string name, Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13> action, Action<Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>> attach, ulong id = 0, string[] argsNames = null)
        {
            UnityEngine.Debug.Assert((argsNames is null) || (argsNames is not null && argsNames.Length == 14), argsErrorMessage);

            void Send(List<object> l)
            {
                var t0 = (T0)l[0];
                var t1 = (T1)l[1];
                var t2 = (T2)l[2];
                var t3 = (T3)l[3];
                var t4 = (T4)l[4];
                var t5 = (T5)l[5];
                var t6 = (T6)l[6];
                var t7 = (T7)l[7];
                var t8 = (T8)l[8];
                var t9 = (T9)l[9];
                var t10 = (T10)l[10];
                var t11 = (T11)l[11];
                var t12 = (T12)l[12];
                var t13 = (T13)l[13];

                action(t0, t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13);
            };
            List<(Type, string)> awaitedValues = new() { (typeof(T0), argsNames?[0] ?? "T0"), (typeof(T1), argsNames?[1] ?? "T1"), (typeof(T2), argsNames?[2] ?? "T2"), (typeof(T3), argsNames?[3] ?? "T3"), (typeof(T4), argsNames?[4] ?? "T4"),
                                                      (typeof(T5), argsNames?[5] ?? "T5"), (typeof(T1), argsNames?[6] ?? "T6"), (typeof(T7), argsNames?[7] ?? "T7"), (typeof(T8), argsNames?[8] ?? "T8"), (typeof(T9), argsNames?[9] ?? "T9"),
                                                      (typeof(T10), argsNames?[10] ?? "T10"), (typeof(T11), argsNames?[11] ?? "T11"), (typeof(T12), argsNames?[12] ?? "T12"), (typeof(T13), argsNames?[13] ?? "T13")
                                                    };

            IntraverseEvent n = GetEvent(id, name, Send, awaitedValues);
            attach((t0, t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13) => n.Called(new() { t0, t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13 }));
            return n;
        }

        public static IntraverseEvent GetOrCreate<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(string name, Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14> action, Action<Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>> attach, ulong id = 0, string[] argsNames = null)
        {
            UnityEngine.Debug.Assert((argsNames is null) || (argsNames is not null && argsNames.Length == 15), argsErrorMessage);

            void Send(List<object> l)
            {
                var t0 = (T0)l[0];
                var t1 = (T1)l[1];
                var t2 = (T2)l[2];
                var t3 = (T3)l[3];
                var t4 = (T4)l[4];
                var t5 = (T5)l[5];
                var t6 = (T6)l[6];
                var t7 = (T7)l[7];
                var t8 = (T8)l[8];
                var t9 = (T9)l[9];
                var t10 = (T10)l[10];
                var t11 = (T11)l[11];
                var t12 = (T12)l[12];
                var t13 = (T13)l[13];
                var t14 = (T14)l[14];

                action(t0, t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14);
            };
            List<(Type, string)> awaitedValues = new() { (typeof(T0), argsNames?[0] ?? "T0"), (typeof(T1), argsNames?[1] ?? "T1"), (typeof(T2), argsNames?[2] ?? "T2"), (typeof(T3), argsNames?[3] ?? "T3"), (typeof(T4), argsNames?[4] ?? "T4"),
                                                      (typeof(T5), argsNames?[5] ?? "T5"), (typeof(T1), argsNames?[6] ?? "T6"), (typeof(T7), argsNames?[7] ?? "T7"), (typeof(T8), argsNames?[8] ?? "T8"), (typeof(T9), argsNames?[9] ?? "T9"),
                                                      (typeof(T10), argsNames?[10] ?? "T10"), (typeof(T11), argsNames?[11] ?? "T11"), (typeof(T12), argsNames?[12] ?? "T12"), (typeof(T13), argsNames?[13] ?? "T13"), (typeof(T14), argsNames?[14] ?? "T14")
                                                    };

            IntraverseEvent n = GetEvent(id, name, Send, awaitedValues);
            attach((t0, t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14) => n.Called(new() { t0, t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14 }));
            return n;
        }

        public static IntraverseEvent GetOrCreate<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(string name, Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15> action, Action<Action<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>> attach, ulong id = 0, string[] argsNames = null)
        {
            UnityEngine.Debug.Assert((argsNames is null) || (argsNames is not null && argsNames.Length == 16), argsErrorMessage);

            void Send(List<object> l)
            {
                var t0 = (T0)l[0];
                var t1 = (T1)l[1];
                var t2 = (T2)l[2];
                var t3 = (T3)l[3];
                var t4 = (T4)l[4];
                var t5 = (T5)l[5];
                var t6 = (T6)l[6];
                var t7 = (T7)l[7];
                var t8 = (T8)l[8];
                var t9 = (T9)l[9];
                var t10 = (T10)l[10];
                var t11 = (T11)l[11];
                var t12 = (T12)l[12];
                var t13 = (T13)l[13];
                var t14 = (T14)l[14];
                var t15 = (T15)l[15];

                action(t0, t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15);
            };
            List<(Type, string)> awaitedValues = new() { (typeof(T0), argsNames?[0] ?? "T0"), (typeof(T1), argsNames?[1] ?? "T1"), (typeof(T2), argsNames?[2] ?? "T2"), (typeof(T3), argsNames?[3] ?? "T3"), (typeof(T4), argsNames?[4] ?? "T4"),
                                                      (typeof(T5), argsNames?[5] ?? "T5"), (typeof(T1), argsNames?[6] ?? "T6"), (typeof(T7), argsNames?[7] ?? "T7"), (typeof(T8), argsNames?[8] ?? "T8"), (typeof(T9), argsNames?[9] ?? "T9"),
                                                      (typeof(T10), argsNames?[10] ?? "T10"), (typeof(T11), argsNames?[11] ?? "T11"), (typeof(T12), argsNames?[12] ?? "T12"), (typeof(T13), argsNames?[13] ?? "T13"), (typeof(T14), argsNames?[14] ?? "T14"),
                                                      (typeof(T15), argsNames?[15] ?? "T15")
                                                    };

            IntraverseEvent n = GetEvent(id, name, Send, awaitedValues);
            attach((t0, t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15) => n.Called(new() { t0, t1, t2, t3, t4, t5, t6, t7, t8, t9, t10, t11, t12, t13, t14, t15 }));
            return n;
        }

        private static IntraverseEvent GetEvent(ulong id, string name, Action<List<object>> send, List<(Type, string)> awaitedValues)
        {
            IntraverseEvent n = EventModuleController.Controller.GetEntity(id);

            if (n is null)
            {
                n = new IntraverseEvent(name, send, awaitedValues);
            }
            else
            {
                n.name = name;
                n.send = send;
                n.awaitedValues = awaitedValues;
            }

            if (send is null)
                n.send = (obj) => n.Called(obj);

            return n;
        }
    }

    #endregion
}