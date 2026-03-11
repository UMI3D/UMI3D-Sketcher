/*
Copyright 2019 - 2021 Inetum

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

using inetum.unityUtils;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.UI
{
    public class ScreenLocker : Singleton<ScreenLocker>
    {
        protected VisualElement root;
        protected VisualElement logo;
        bool isDisplayed = false;
        bool anim = false;

        public ScreenLocker()
        {
        }

        public ScreenLocker(VisualElement root, bool display = true, bool anim = true) : this()
        {
            this.root = root;
            this.logo = root.Q<VisualElement>("logo");
            this.logo.Q<VisualElement>("inverted_logo").transform.rotation = Quaternion.Euler(0, 180, 0);
            SetAfterFrame();
            this.logo.RegisterCallback<TransitionEndEvent>(Anim);
            Display(display, anim);
            SketchAPI.onLockViewRequired.AddListener((b, a) => { Display(b, a); });
        }

        private void Display(bool display, bool anim)
        {
            this.isDisplayed = display;
            this.anim = anim;
            if (display)
            {
                this.root.Display();
                if (anim)
                    Anim(null);
            }
            else
                this.root.Hide();
        }

        async void SetAfterFrame()
        {
            //logo.style.rotate = new Rotate(Angle.Degrees(0));
            this.logo.style.scale = new Scale(Vector3.one);
            await Task.Yield();
            //logo.style.transitionDuration = new List<TimeValue>() { new(1, TimeUnit.Second) };
            //logo.style.transitionTimingFunction = new List<EasingFunction>() { EasingMode.Linear };
            //logo.style.transitionProperty = new List<StylePropertyName>() { "rotate" };
            this.logo.style.transitionDuration = new List<TimeValue>() { new(1, TimeUnit.Second) };
            this.logo.style.transitionTimingFunction = new List<EasingFunction>() { EasingMode.EaseInOutSine };
            this.logo.style.transitionProperty = new List<StylePropertyName>() { "scale" };
        }

        async void Anim(TransitionEndEvent _)
        {
            if (this.isDisplayed && this.anim)
            {
                if (_ is null)
                {
                    await Task.Yield();
                    await Task.Yield();
                }

                await Task.Yield();
                //logo.style.rotate = new Rotate(Angle.Degrees(logo.resolvedStyle.rotate.angle.ToDegrees() + 90));
                this.logo.style.scale = new Scale(new Vector3(Mathf.Sign(this.logo.resolvedStyle.scale.value.x) * -1, 1, 1));
            }
        }

        public static void Display()
        {
            Instance.Display(true, false);

        }

        public static void Hide()
        {
            Instance.Display(false, false);
        }
    }
}