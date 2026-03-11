using DigitalTwinMaker.UI;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.PopUp
{
    public class NothingHerePopUp : AbstractPopUp
    {
        private readonly int width = 400;
        private readonly int height = 200;
        private readonly int g_width = 10;
        private readonly int p_height = 20;
        private readonly int b_check_p = 18;
        private readonly int b_check_g = 14;
        private readonly int b_height = 8;
        private readonly float p_v = 80f;
        private float pc_hndcp;
        private readonly float pc_hndcp_ez = 0.8f;
        private readonly float pc_hndcp_med = 0.95f;
        private readonly float pc_hndcp_hrd = 1.1f;
        private readonly float pc_hndcp_xtrm = 1.7f;

        private VisualElement p1;
        private VisualElement p2;
        private VisualElement b;

        private Toggle ez;
        private Toggle med;
        private Toggle hrd;
        private Toggle xtrm;

        private Label scr;
        private int scr_p1 = 0;
        private int scr_p2 = 0;

        private float v = 0f;
        private Vector2 dir = new();

        private bool live = false;
        private IEnumerator current;

        public NothingHerePopUp(VisualElement popUp) : base(popUp)
        {
            BindUI();

            this.pc_hndcp = this.pc_hndcp_ez;
        }

        private void BindUI()
        {
            this.p1 = this.popUp.Q<VisualElement>("nothingP1");
            this.p2 = this.popUp.Q<VisualElement>("nothingP2");
            this.b = this.popUp.Q<VisualElement>("nothingB");

            this.scr = this.popUp.Q<Label>("nothingScr");

            this.ez = this.popUp.Q<Toggle>("nothingEz");
            this.ez.pickingMode = PickingMode.Ignore;
            this.ez.SetValueWithoutNotify(true);
            this.ez.RegisterValueChangedCallback((b) =>
            {
                this.ez.pickingMode = PickingMode.Ignore;

                this.med.SetValueWithoutNotify(false);
                this.med.pickingMode = PickingMode.Position;

                this.hrd.SetValueWithoutNotify(false);
                this.hrd.pickingMode = PickingMode.Position;

                this.xtrm.SetValueWithoutNotify(false);
                this.xtrm.pickingMode = PickingMode.Position;

                this.pc_hndcp = this.pc_hndcp_ez;

                this.scr_p1 = 0;
                this.scr_p2 = 0;

                ResetFld();
                ShowScr();
            });

            this.med = this.popUp.Q<Toggle>("nothingMed");
            this.med.RegisterValueChangedCallback((b) =>
            {
                this.ez.SetValueWithoutNotify(false);
                this.ez.pickingMode = PickingMode.Position;

                this.med.pickingMode = PickingMode.Ignore;

                this.hrd.SetValueWithoutNotify(false);
                this.hrd.pickingMode = PickingMode.Position;

                this.xtrm.SetValueWithoutNotify(false);
                this.xtrm.pickingMode = PickingMode.Position;

                this.pc_hndcp = this.pc_hndcp_med;

                this.scr_p1 = 0;
                this.scr_p2 = 0;

                ResetFld();
                ShowScr();
            });

            this.hrd = this.popUp.Q<Toggle>("nothingHrd");
            this.hrd.RegisterValueChangedCallback((b) =>
            {
                this.ez.SetValueWithoutNotify(false);
                this.ez.pickingMode = PickingMode.Position;

                this.med.SetValueWithoutNotify(false);
                this.med.pickingMode = PickingMode.Position;

                this.hrd.pickingMode = PickingMode.Ignore;

                this.xtrm.SetValueWithoutNotify(false);
                this.xtrm.pickingMode = PickingMode.Position;

                this.pc_hndcp = this.pc_hndcp_hrd;

                this.scr_p1 = 0;
                this.scr_p2 = 0;

                ResetFld();
                ShowScr();
            });

            this.xtrm = this.popUp.Q<Toggle>("nothingXtrm");
            this.xtrm.RegisterValueChangedCallback((b) =>
            {
                this.ez.SetValueWithoutNotify(false);
                this.ez.pickingMode = PickingMode.Position;

                this.med.SetValueWithoutNotify(false);
                this.med.pickingMode = PickingMode.Position;

                this.hrd.SetValueWithoutNotify(false);
                this.hrd.pickingMode = PickingMode.Position;

                this.xtrm.pickingMode = PickingMode.Ignore;

                this.pc_hndcp = this.pc_hndcp_xtrm;

                this.scr_p1 = 0;
                this.scr_p2 = 0;

                ResetFld();
                ShowScr();
            });

            this.popUp.Q<Button>("closeNothingPopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };
        }

        public override void OpenPopUp()
        {
            if (this.live)
                return;

            base.OpenPopUp();

            this.live = true;
            this.current = NothingCorout();

            ResetFld();
            ShowScr();
            UIManager.StartCoroutine(this.current);
        }

        private void ResetFld()
        {
            this.p1.style.top = new StyleLength(this.height / 2);
            this.p2.style.top = new StyleLength(this.height / 2);

            this.b.style.top = new StyleLength(this.height / 2);
            this.b.style.left = new StyleLength(this.width / 2);

            this.v = 80f;
            this.dir = new Vector2((Random.Range(0, 2) == 0) ? -1f : 1f, Random.Range(0.4f, 1f) * ((Random.Range(0, 2) == 0) ? -1f : 1f)).normalized;
        }

        private void ShowScr()
        {
            this.scr.text = "<color=#00FF00>" + this.scr_p1 + "</color> - <color=#FF0000>" + this.scr_p2 + "</color>";
        }

        private IEnumerator NothingCorout()
        {
            var newBPos = new Vector2();
            float offsetP1B;
            float offsetP2B;

            this.scr.text = "3";

            yield return new WaitForSeconds(1f);

            this.scr.text = "2";

            yield return new WaitForSeconds(1f);

            this.scr.text = "1";

            yield return new WaitForSeconds(1f);

            this.scr.text = "Go !";

            yield return new WaitForSeconds(0.2f);

            ShowScr();

            while (this.live)
            {
                if (Input.GetKey(KeyCode.UpArrow))
                    this.p1.style.top = new StyleLength(Mathf.Max(this.p_height / 2, this.p1.style.top.value.value - (this.p_v * Time.deltaTime)));

                if (Input.GetKey(KeyCode.DownArrow))
                    this.p1.style.top = new StyleLength(Mathf.Min(this.height - this.p_height / 2, this.p1.style.top.value.value + (this.p_v * Time.deltaTime)));

                newBPos.y = this.b.style.top.value.value + this.dir.y * this.v * Time.deltaTime;

                if (newBPos.y <= this.b_height / 2)
                {
                    //newBPos.y = 2 * (b_height / 2) - newBPos.y;

                    if (this.dir.y < 0)
                    {
                        this.dir.y = -this.dir.y;
                    }
                }
                else if (newBPos.y >= this.height - this.b_height / 2)
                {
                    //newBPos.y = height - (newBPos.y - (height - b_height / 2));

                    if (this.dir.y > 0)
                    {
                        this.dir.y = -this.dir.y;
                    }
                }

                newBPos.x = this.b.style.left.value.value + this.dir.x * this.v * Time.deltaTime;

                this.b.style.top = new StyleLength(newBPos.y);
                this.b.style.left = new StyleLength(newBPos.x);

                offsetP1B = newBPos.y - this.p1.style.top.value.value;
                offsetP2B = newBPos.y - this.p2.style.top.value.value;

                if (Mathf.Abs(offsetP2B) >= (this.p_height + this.b_height) / 4)
                {
                    if (offsetP2B > 0)
                        this.p2.style.top = new StyleLength(Mathf.Min(this.height - this.p_height / 2, this.p2.style.top.value.value + (this.p_v * this.pc_hndcp * Time.deltaTime)));
                    else
                        this.p2.style.top = new StyleLength(Mathf.Max(this.p_height / 2, this.p2.style.top.value.value - (this.p_v * this.pc_hndcp * Time.deltaTime)));

                    offsetP2B = newBPos.y - this.p2.style.top.value.value;
                }

                if (newBPos.x <= this.b_check_p && Mathf.Abs(offsetP1B) <= (this.p_height + this.b_height) / 2)
                {
                    if (this.dir.x < 0)
                    {
                        this.dir.x = -this.dir.x;
                        this.v += 5;
                    }
                }
                else if (newBPos.x >= this.width - this.b_check_p && Mathf.Abs(offsetP2B) <= (this.p_height + this.b_height) / 2)
                {
                    if (this.dir.x > 0)
                    {
                        this.dir.x = -this.dir.x;
                        this.v += 5;
                    }
                }
                else if (newBPos.x <= this.b_check_g)
                {
                    this.scr_p2++;
                    ShowScr();
                    ResetFld();
                }
                else if (newBPos.x >= this.width - this.b_check_g)
                {
                    this.scr_p1++;
                    ShowScr();
                    ResetFld();
                }

                yield return null;
            }
        }

        public override void ClosePopUp()
        {
            if (!this.live)
                return;

            base.ClosePopUp();

            this.live = false;

            UIManager.Instance.StopCoroutine(this.current);
        }

        public override void ValidatePopUp()
        {

        }
    }
}