#if UNITY_EDITOR

using DigitalTwinMaker;
using Intraverse.Common.Services.Metadata;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using umi3d.edk;
using umi3d.edk.collaboration;
using UnityEngine;

public class TestMetadata : MonoBehaviour
{
    private const string ADDON_ID = "FRAISE_ADDON";

    private readonly float[] defaultVector = new float[] { .1f, .2f, .3f, .4f, .5f };

    private readonly Metadata original = new()
    {
        ExperienceId = "1",
        Data = "Fraise",
        IntraverseId = null,
        IsInternal = true,
        IsPublic = false,
        PlaceId = "place-id",
        OwnerIds = new List<string> { "owner-id" },
        Tags = new List<string>() { "fruit", "addon" },
        UserId = "user-id",
        WorldId = "world-id",
        Vector = new float[] { .1f, .2f, .3f, .4f, .5f }
    };

    private MetadataManager manager;

    private UMI3DCollaborationUser user;

    // Start is called before the first frame update
    private void Start()
    {
        this.manager = MetadataManager.Instance;
        this.manager.SetUrl("https://metadata-dev-api.azurewebsites.net/api");

        UMI3DServer.Instance.OnUserActive.AddListener(u => this.user = u as UMI3DCollaborationUser);
    }

    [ContextMenu("Test Addon Data")]
    public async Task TestAddonData()
    {
        try
        {
            ///
            Debug.Log("Delete all");
            MetadataDeleteResult deleteAllResult = await this.manager.DeleteAllAddonData(ADDON_ID);
            Debug.Assert(deleteAllResult.IsAcknowledged);

            Debug.Log("Start");
            MetadataInsertResult result = await this.manager.InsertAddonData(ADDON_ID, this.original);
            Debug.Log(message: "Insert " + (result != null));
            Metadata metadataPulled = await this.manager.GetAddonData(ADDON_ID, result.Id);
            Debug.Log(message: "Get");
            Debug.Assert(CompareMetadata(this.original, metadataPulled, false));
            Debug.Log(message: "Get compare");
            ///////
            List<MetadataSearchResult> resultSearched = await this.manager.GetAddonDataBySimilarity(ADDON_ID, this.defaultVector, new() { threshold = 1 });
            Debug.Log(message: "SEARCH BY SIMILARITY");
            Debug.Assert(resultSearched?.Count == 1, resultSearched?.Count);
            Debug.Assert(resultSearched?.FirstOrDefault()?.Document.IntraverseId == result.Id);

            //////

            List<Metadata> metadatasPulled = await this.manager.GetAllAddonData(ADDON_ID);
            Debug.Log(message: "Get All");
            Debug.Assert(metadatasPulled.Count == 1, metadatasPulled.Count);
            Debug.Assert(CompareMetadata(this.original, metadatasPulled.FirstOrDefault(), false));
            Debug.Log(message: "Get All compare");

            //////

            MetadataDeleteResult deleteResult = await this.manager.DeleteAddonData(ADDON_ID, result.Id);
            Debug.Assert(deleteResult.DeletedCount == 1);
            Debug.Log(message: "Deleted");

        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
    }

    [ContextMenu("Test User Data")]
    public async Task TestUserData()
    {
        if (this.user == null)
        {
            Debug.LogError("user null");
            return;
        }

        try
        {

            ///
            Debug.Log("Delete all");
            MetadataDeleteResult deleteAllResult = await this.manager.DeleteAllUserData(ADDON_ID, this.user);
            Debug.Assert(deleteAllResult.IsAcknowledged);

            MetadataInsertResult result = await this.manager.InsertUserData(ADDON_ID, this.user, this.original);

            Metadata metadataPulled = await this.manager.GetUserData(ADDON_ID, this.user, result.Id);

            Debug.Assert(CompareMetadata(this.original, metadataPulled, true));

            ///////

            List<Metadata> metadatasPulled = await this.manager.GetAllUserData(ADDON_ID, this.user);
            Debug.Assert(metadatasPulled.Count == 1);
            Debug.Assert(CompareMetadata(this.original, metadatasPulled.FirstOrDefault(), true));

            //////

            MetadataDeleteResult deleteResult = await this.manager.DeleteUserData(ADDON_ID, this.user, result.Id);
            Debug.Assert(deleteResult.DeletedCount == 1);
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
        }
    }

    private bool CompareMetadata(Metadata left, Metadata right, bool userData)
    {
        if (left != null && right == null)
            return false;

        if (left == null && right != null)
            return false;

        if (left.ExperienceId != right.ExperienceId)
        {
            Debug.LogError($"Different experience id {left.ExperienceId} != {right.ExperienceId}");
            return false;
        }

        if (left.Data != right.Data)
        {
            Debug.LogError($"Different Data {left.Data} != {right.Data}");
            return false;
        }

        if (left.PlaceId != right.PlaceId)
        {
            Debug.LogError($"Different PlaceId {left.PlaceId} != {right.PlaceId}");
            return false;
        }

        if (left.Tags?.Count != right.Tags?.Count)
        {
            Debug.LogError($"Different Tags.Count {left.Tags?.Count} != {right.Tags?.Count}");
            return false;
        }

        if (left.WorldId != right.WorldId)
        {
            Debug.LogError($"Different WorldId {left.WorldId} != {right.WorldId}");
            return false;
        }

        if (left.Vector?.Length != right.Vector?.Length)
        {
            Debug.LogError($"Different Vector.Count {left.Vector?.Length} != {right.Vector?.Length}");
            return false;
        }

        if (userData)
        {
            if (left.OwnerIds?.Count + 1 != right.OwnerIds?.Count)
            {
                Debug.LogError($"Different OwnerIds.Count {left.OwnerIds?.Count} != {right.OwnerIds?.Count}");

                foreach (string id in right?.OwnerIds)
                {
                    Debug.LogError("- " + id);
                }

                return false;
            }

            if (left.IsPublic != right.IsPublic)
            {
                Debug.LogError($"Different IsPublic {left.IsPublic} != {right.IsPublic}");
                return false;
            }

            if (left.IsInternal != right.IsInternal)
            {
                Debug.LogError($"Different IsInternal {left.IsInternal} != {right.IsInternal}");
                return false;
            }
        }

        return true;
    }
}

#endif