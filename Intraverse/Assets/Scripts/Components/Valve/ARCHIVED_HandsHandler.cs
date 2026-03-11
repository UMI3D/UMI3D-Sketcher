/*
using System.Collections;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.userCapture;
using UnityEngine;


public class HandsHandler : MonoBehaviour
{
    private UMI3DAvatarNode avatar;

    private static readonly string pathStart = "Hands/";
    private static readonly string defaultModel = "Hand.gltf";
    private static readonly string glovesModel = "Hand_Glove.gltf";
    private static readonly string burntModel = "Hand_Burnt.gltf";
    private static readonly string cartoonBurntModel = "Hand_Burnt_Cartoon.gltf";
    private static Vector3 rotationOffset = new Vector3(-90, 0, 0);
    private static Vector3 positionOffset = new Vector3(0, 0, 0);
    private static Vector3 handSize = new Vector3(.05f, .4f, .12f);

    private GameObject leftHandContainer = null;
    private GameObject rightHandContainer = null;

    private readonly Dictionary<string, UMI3DModel> leftHandModels = new Dictionary<string, UMI3DModel>();
    private readonly Dictionary<string, UMI3DModel> rightHandModels = new Dictionary<string, UMI3DModel>();

    private string shownLeft;
    private string shownRight;

    private string glovesEquipped = "";

    private readonly Transform leftHandFollow = null;
    private readonly Transform rightHandFollow = null;

    public void Setup(UMI3DAvatarNode avatar)
    {
        this.avatar = avatar;

        StartCoroutine(Setup());
    }

    private IEnumerator Setup()
    {
        yield return null;


        shownLeft = defaultModel;
        shownRight = defaultModel;

        if (avatar.dicoBones.ContainsKey(umi3d.common.userCapture.BoneType.RightHand))
        {
            //todo project hand on bone

            rightHandContainer = new GameObject("Right Hand")
            {
                tag = "HandR"
            };
            rightHandContainer.AddComponent<HandHandler>().handler = this;
            rightHandContainer.transform.SetParent(DigitalTwinMaker.TwinPlayer.Instance.root);
            rightHandContainer.AddComponent<UMI3DNode>();
            rightHandContainer.AddComponent<Rigidbody>().isKinematic = false;
            rightHandContainer.AddComponent<BoxCollider>().size = handSize;

            rightHandModels.Add(defaultModel, AddModel(rightHandContainer.transform, defaultModel, true));
            rightHandModels.Add(glovesModel, AddModel(rightHandContainer.transform, glovesModel, false));
            rightHandModels.Add(burntModel, AddModel(rightHandContainer.transform, burntModel, false));
            rightHandModels.Add(cartoonBurntModel, AddModel(rightHandContainer.transform, cartoonBurntModel, false));

            //rightHandFollow = avatar.dicoBones[umi3d.common.userCapture.BoneType.RightHand];

            OnUpdate();
        }
        if (avatar.dicoBones.ContainsKey(umi3d.common.userCapture.BoneType.LeftHand))
        {
            //todo project hand on bone

            leftHandContainer = new GameObject("Left Hand")
            {
                tag = "HandL"
            };
            leftHandContainer.AddComponent<HandHandler>().handler = this;
            leftHandContainer.transform.SetParent(DigitalTwinMaker.TwinPlayer.Instance.root);
            leftHandContainer.AddComponent<UMI3DNode>();
            leftHandContainer.AddComponent<Rigidbody>().isKinematic = false;
            leftHandContainer.AddComponent<BoxCollider>().size = handSize;

            leftHandModels.Add(defaultModel, AddModel(leftHandContainer.transform, defaultModel, true, true));
            leftHandModels.Add(glovesModel, AddModel(leftHandContainer.transform, glovesModel, false, true));
            leftHandModels.Add(burntModel, AddModel(leftHandContainer.transform, burntModel, false, true));
            leftHandModels.Add(cartoonBurntModel, AddModel(leftHandContainer.transform, cartoonBurntModel, false, true));

            //leftHandFollow = pair.Go.transform;

            OnUpdate();
        }
    }


    public UMI3DModel AddModel(Transform parent, string path, bool isActive, bool isLeft = false)
    {
        var go = new GameObject(path)
        {
            tag = "Hand"
        };
        go.transform.SetParent(parent);
        go.transform.localPosition = positionOffset;
        go.transform.localRotation = Quaternion.Euler(rotationOffset);
        go.transform.localScale = Vector3.one;

        UMI3DModel model = go.AddComponent<UMI3DModel>();

        model.objectModel.GetValue().variants.Add(new UMI3DResourceFile()
        {
            isLocalFile = true,
            path = pathStart + path
        });
        model.objectHasCollider.SetValue(false);

        if (isLeft) model.transform.localScale = new Vector3(-1, 1, 1);
        if (!isActive) go.SetActive(false);

        return model;
    }

    private void OnDestroy()
    {
        GetDestroyed();
    }

    private void Update()
    {
        OnUpdate();
    }

    private void OnUpdate()
    {
        if (leftHandContainer != null)
        {
            leftHandContainer.transform.position = leftHandFollow.position;
            leftHandContainer.transform.rotation = leftHandFollow.rotation;
        }

        if (rightHandContainer != null)
        {
            rightHandContainer.transform.position = rightHandFollow.position;
            rightHandContainer.transform.rotation = rightHandFollow.rotation;
        }
    }

    public void GetDestroyed()
    {
        if (leftHandContainer != null) Destroy(leftHandContainer.gameObject);
        if (rightHandContainer != null) Destroy(rightHandContainer.gameObject);
    }

    public void SetDefaultHands()
    {
        glovesEquipped = "";
        SetHands(defaultModel);
    }

    public bool EquipGloves(string str)
    {
        if (shownLeft == burntModel || shownRight == burntModel)
            return false;

        glovesEquipped = str;
        SetHands(glovesModel);

        return true;
    }

    public void GetBurnt(bool leftHand, string glovesNeeded)
    {
        if (shownLeft == glovesModel && shownRight == glovesModel && (glovesNeeded == "" || glovesEquipped == glovesNeeded))
            return;

        glovesEquipped = "";

        if (leftHand)
            SetLeftHand(burntModel);
        else
            SetRightHand(burntModel);
    }

    public void HealBurns()
    {
        if (shownLeft == burntModel)
        {
            glovesEquipped = "";

            SetLeftHand(defaultModel);
        }

        if (shownRight == burntModel)
        {
            glovesEquipped = "";

            SetRightHand(defaultModel);
        }
    }

    public string GlovesEquipped()
    {
        return glovesEquipped;
    }

    #region Private Setters

    private void SetLeftHand(string path)
    {
        if (avatar.dicoBones.ContainsKey(umi3d.common.userCapture.BoneType.LeftHand))
        {
            leftHandModels[shownLeft].gameObject.SetActive(false);
            leftHandModels[path].gameObject.SetActive(true);
        }
        shownLeft = path;

    }

    private void SetRightHand(string path)
    {
        if (avatar.dicoBones.ContainsKey(umi3d.common.userCapture.BoneType.RightHand))
        {
            rightHandModels[shownRight].gameObject.SetActive(false);
            rightHandModels[path].gameObject.SetActive(true);
        }
        shownRight = path;
    }

    private void SetHands(string path)
    {
        SetLeftHand(path);

        SetRightHand(path);
    }

    #endregion
}
*/