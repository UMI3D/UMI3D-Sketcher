using DigitalTwinMaker.UI;
using dtm.xrstories;
using UnityEngine.UIElements;

public class ExportSCORMPackagePopUp : AbstractPopUp
{
    private TextField packageIdField;
    private TextField organizationIdField;
    private TextField trainingNameField;
    private TextField courseNameField;
    private TextField courseHeaderField;

    public ExportSCORMPackagePopUp(VisualElement popUp) : base(popUp)
    {
        BindUI();

        SketchAPI.OnReset += Reset;
    }

    private void BindUI()
    {
        popUp.Q<Button>("closeScormPopUp").clickable.clicked += () =>
        {
            ClosePopUp();
        };

        popUp.Q<Button>("scormCancelBtn").clickable.clicked += () =>
        {
            ClosePopUp();
        };

        packageIdField = popUp.Q<TextField>("package-id-field");
        organizationIdField = popUp.Q<TextField>("organization-id-field");
        trainingNameField = popUp.Q<TextField>("training-name-field");
        courseNameField = popUp.Q<TextField>("course-name-field");
        courseHeaderField = popUp.Q<TextField>("course-header-field");

        Button validateButton = popUp.Q<Button>("scormValidateBtn");
        validateButton.clickable.clicked += ValidatePopUp;
    }

    public override void ValidatePopUp()
    {
        SCORMExporter.ExportToSCORMPackage(packageIdField.value, organizationIdField.value, trainingNameField.value, courseNameField.value, courseHeaderField.value);

        ClosePopUp();
    }

    private void Reset()
    {
        packageIdField.value = string.Empty;
        organizationIdField.value = string.Empty;
        trainingNameField.value = string.Empty;
        courseNameField.value = string.Empty;
        courseHeaderField.value = string.Empty;
    }
}
