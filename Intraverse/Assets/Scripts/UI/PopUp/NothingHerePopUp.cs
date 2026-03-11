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
        private Vector2 dir = new Vector2();

        private bool live = false;
        private IEnumerator current;

        public NothingHerePopUp(VisualElement popUp) : base(popUp)
        {
            BindUI();

            pc_hndcp = pc_hndcp_ez;
        }

        private void BindUI()
        {
            p1 = popUp.Q<VisualElement>("nothingP1");
            p2 = popUp.Q<VisualElement>("nothingP2");
            b = popUp.Q<VisualElement>("nothingB");

            scr = popUp.Q<Label>("nothingScr");

            ez = popUp.Q<Toggle>("nothingEz");
            ez.pickingMode = PickingMode.Ignore;
            ez.SetValueWithoutNotify(true);
            ez.RegisterValueChangedCallback((b) =>
            {
                ez.pickingMode = PickingMode.Ignore;

                med.SetValueWithoutNotify(false);
                med.pickingMode = PickingMode.Position;

                hrd.SetValueWithoutNotify(false);
                hrd.pickingMode = PickingMode.Position;

                xtrm.SetValueWithoutNotify(false);
                xtrm.pickingMode = PickingMode.Position;

                pc_hndcp = pc_hndcp_ez;

                scr_p1 = 0;
                scr_p2 = 0;

                ResetFld();
                ShowScr();
            });

            med = popUp.Q<Toggle>("nothingMed");
            med.RegisterValueChangedCallback((b) =>
            {
                ez.SetValueWithoutNotify(false);
                ez.pickingMode = PickingMode.Position;

                med.pickingMode = PickingMode.Ignore;

                hrd.SetValueWithoutNotify(false);
                hrd.pickingMode = PickingMode.Position;

                xtrm.SetValueWithoutNotify(false);
                xtrm.pickingMode = PickingMode.Position;

                pc_hndcp = pc_hndcp_med;

                scr_p1 = 0;
                scr_p2 = 0;

                ResetFld();
                ShowScr();
            });

            hrd = popUp.Q<Toggle>("nothingHrd");
            hrd.RegisterValueChangedCallback((b) =>
            {
                ez.SetValueWithoutNotify(false);
                ez.pickingMode = PickingMode.Position;

                med.SetValueWithoutNotify(false);
                med.pickingMode = PickingMode.Position;

                hrd.pickingMode = PickingMode.Ignore;

                xtrm.SetValueWithoutNotify(false);
                xtrm.pickingMode = PickingMode.Position;

                pc_hndcp = pc_hndcp_hrd;

                scr_p1 = 0;
                scr_p2 = 0;

                ResetFld();
                ShowScr();
            });

            xtrm = popUp.Q<Toggle>("nothingXtrm");
            xtrm.RegisterValueChangedCallback((b) =>
            {
                ez.SetValueWithoutNotify(false);
                ez.pickingMode = PickingMode.Position;

                med.SetValueWithoutNotify(false);
                med.pickingMode = PickingMode.Position;

                hrd.SetValueWithoutNotify(false);
                hrd.pickingMode = PickingMode.Position;

                xtrm.pickingMode = PickingMode.Ignore;

                pc_hndcp = pc_hndcp_xtrm;

                scr_p1 = 0;
                scr_p2 = 0;

                ResetFld();
                ShowScr();
            });

            popUp.Q<Button>("closeNothingPopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };
        }

        public override void OpenPopUp()
        {
            if (live)
                return;

            base.OpenPopUp();

            live = true;
            current = NothingCorout();

            ResetFld();
            ShowScr();
            UIManager.StartCoroutine(current);
        }

        private void ResetFld()
        {
            p1.style.top = new StyleLength(height / 2);
            p2.style.top = new StyleLength(height / 2);

            b.style.top = new StyleLength(height / 2);
            b.style.left = new StyleLength(width / 2);

            v = 80f;
            dir = new Vector2((Random.Range(0, 2) == 0) ? -1f : 1f, Random.Range(0.4f, 1f) * ((Random.Range(0, 2) == 0) ? -1f : 1f)).normalized;
        }

        private void ShowScr()
        {
            scr.text = "<color=#00FF00>" + scr_p1 + "</color> - <color=#FF0000>" + scr_p2 + "</color>";
        }

        private IEnumerator NothingCorout()
        {
            var newBPos = new Vector2();
            float offsetP1B;
            float offsetP2B;

            scr.text = "3";

            yield return new WaitForSeconds(1f);

            scr.text = "2";

            yield return new WaitForSeconds(1f);

            scr.text = "1";

            yield return new WaitForSeconds(1f);

            scr.text = "Go !";

            yield return new WaitForSeconds(0.2f);

            ShowScr();

            while (live)
            {
                if (Input.GetKey(KeyCode.UpArrow))
                    p1.style.top = new StyleLength(Mathf.Max(p_height / 2, p1.style.top.value.value - (p_v * Time.deltaTime)));

                if (Input.GetKey(KeyCode.DownArrow))
                    p1.style.top = new StyleLength(Mathf.Min(height - p_height / 2, p1.style.top.value.value + (p_v * Time.deltaTime)));

                newBPos.y = b.style.top.value.value + dir.y * v * Time.deltaTime;

                if (newBPos.y <= b_height / 2)
                {
                    //newBPos.y = 2 * (b_height / 2) - newBPos.y;

                    if (dir.y < 0)
                    {
                        dir.y = -dir.y;
                    }
                }
                else if (newBPos.y >= height - b_height / 2)
                {
                    //newBPos.y = height - (newBPos.y - (height - b_height / 2));

                    if (dir.y > 0)
                    {
                        dir.y = -dir.y;
                    }
                }

                newBPos.x = b.style.left.value.value + dir.x * v * Time.deltaTime;

                b.style.top = new StyleLength(newBPos.y);
                b.style.left = new StyleLength(newBPos.x);

                offsetP1B = newBPos.y - p1.style.top.value.value;
                offsetP2B = newBPos.y - p2.style.top.value.value;

                if (Mathf.Abs(offsetP2B) >= (p_height + b_height) / 4)
                {
                    if (offsetP2B > 0)
                        p2.style.top = new StyleLength(Mathf.Min(height - p_height / 2, p2.style.top.value.value + (p_v * pc_hndcp * Time.deltaTime)));
                    else
                        p2.style.top = new StyleLength(Mathf.Max(p_height / 2, p2.style.top.value.value - (p_v * pc_hndcp * Time.deltaTime)));

                    offsetP2B = newBPos.y - p2.style.top.value.value;
                }

                if (newBPos.x <= b_check_p && Mathf.Abs(offsetP1B) <= (p_height + b_height) / 2)
                {
                    if (dir.x < 0)
                    {
                        dir.x = -dir.x;
                        v += 5;
                    }
                }
                else if (newBPos.x >= width - b_check_p && Mathf.Abs(offsetP2B) <= (p_height + b_height) / 2)
                {
                    if (dir.x > 0)
                    {
                        dir.x = -dir.x;
                        v += 5;
                    }
                }
                else if (newBPos.x <= b_check_g)
                {
                    scr_p2++;
                    ShowScr();
                    ResetFld();
                }
                else if (newBPos.x >= width - b_check_g)
                {
                    scr_p1++;
                    ShowScr();
                    ResetFld();
                }

                yield return null;
            }
        }

        public override void ClosePopUp()
        {
            if (!live)
                return;

            base.ClosePopUp();

            live = false;

            UIManager.Instance.StopCoroutine(current);
        }

        public override void ValidatePopUp()
        {

        }
    }
}