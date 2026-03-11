using System.Collections;
using UnityEngine;

namespace dtm.process.variable
{
    /// <summary>
    /// Manage timer variables for the process editor. Value is given in seconds.
    /// </summary>
    public class ProcessTimer : ProcessFloatVariable
    {
        private Coroutine timerCoroutine;

        public ProcessTimer(string name) : base(name)
        {
            Init();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value">Time in seconds</param>
        public ProcessTimer(string name, float value) : base(name, value)
        {
            Init();
        }

        public ProcessTimer(ProcessVariableInformation information) : base(information)
        {
            Init();
        }

        private void Init()
        {
            PlayAPI.onUMI3DStopped.AddListener(Stop);
        }

        /// <summary>
        /// Starts the timer if it has not already started. 
        /// </summary>
        public void Start()
        {
            if (timerCoroutine == null)
            {
                timerCoroutine = DigitalTwinMaker.TwinPlayer.StartCoroutine(UpdateTime());
            }
        }

        private IEnumerator UpdateTime()
        {
            while (true)
            {
                value += Time.deltaTime;
                yield return null;
            }
        }

        /// <summary>
        /// Stops the timer if it was started
        /// </summary>
        public void Stop()
        {
            if (timerCoroutine != null)
            {
                DigitalTwinMaker.TwinPlayer.StopCoroutine(timerCoroutine);
                timerCoroutine = null;
            }
        }

        /// <summary>
        /// Resets the timer to 0s (do not stop it).
        /// </summary>
        public override void ResetValue()
        {
            value = 0;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void Delete()
        {
            base.Delete();

            PlayAPI.onUMI3DStopped.RemoveListener(Stop);
            Stop();
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override ProcessVariableInformation GetInformation()
        {
            var info = new ProcessTimerInformation();

            FillInformationData(info);

            return info;
        }
    }

    public class ProcessTimerInformation : ProcessFloatVariableInformation
    {
    }
}

