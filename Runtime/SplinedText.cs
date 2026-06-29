using UnityEngine;
using TMPro;
using UnityEngine.Splines;

[RequireComponent(typeof(SplineContainer))]
public class SplinedText : MonoBehaviour {
    Spline spline;

    TextMeshPro textObject;
    TextMeshProUGUI textUI;

    TMP_Text textComp;

    float offset = 0.5f;

    [SerializeField, Tooltip("Reverses the text direction - (ltr -> rtl)")] bool reverseTextDirection = false;
    [SerializeField, Tooltip("Changes characters rotation based on splines tangent and normal vectors")] bool rotateCharactersAlongSpline = false;

    [SerializeField][Range(0, 360)] float xRot = 0f;
    [SerializeField][Range(0, 360)] float yRot = 0f;
    [SerializeField][Range(0, 360)] float zRot = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        Bake();
    }

    public void Bake() {
        Setup();

        UpdateTextData();
    }

    void Setup() {
        textComp = null; //default state

        //Gather comps
        if (GetComponent<TextMeshPro>() != null) {
            textObject = GetComponent<TextMeshPro>();
            textComp = textObject.GetComponent<TMP_Text>();
        }
        if (GetComponent<TextMeshProUGUI>() != null) {
            textUI = GetComponent<TextMeshProUGUI>();
            textComp = textUI.GetComponent<TMP_Text>();
        }

        spline = GetComponent<SplineContainer>()[0];
    }

    void UpdateTextData() {
        if (textComp == null || spline == null) { return; }

        //Get latest text information
        textComp.ForceMeshUpdate();

        var textInfo = textComp.textInfo;

        //Average distance between characters
        float characterRatio = 1f / textInfo.characterCount;

        //Gets each character
        for (int i = 0; i < textInfo.characterCount; i++) {
            var _charInfo = textInfo.characterInfo[i];

            if (!_charInfo.isVisible) { //Skip invisible characters
                continue;
            }

            //Current characters distance from start
            float _characterSpacing;

            //Offset from start + reverse if desired
            if (reverseTextDirection) { _characterSpacing = (-offset + (textInfo.characterCount - i)) * characterRatio; }
            else { _characterSpacing = (offset + i) * characterRatio; }

            //Gets vertices into array and finds its mid-baseline point
            var _verts = textInfo.meshInfo[_charInfo.materialReferenceIndex].vertices;
            Vector3 _charMidBaseline = new Vector3((_verts[_charInfo.vertexIndex].x + _verts[_charInfo.vertexIndex + 3].x) / 2f, _charInfo.baseLine, 0f);

            //Spline position, tangent and normal at current characters distance along spline
            var _pos = SplineUtility.EvaluatePosition(spline, _characterSpacing);
            var _tan = SplineUtility.EvaluateTangent(spline, _characterSpacing);
            var _up = SplineUtility.EvaluateUpVector(spline, _characterSpacing);

            //IDK why needed but it is - could cause issues?
            _up = new Vector3(_up.x, _up.y - 1, _up.z);

            Quaternion _characterRot;

            int _insideRot = 0;

            //Rotate characters to stay on same side of the spline - might also fail
            if (Vector3.Angle(_pos, Vector3.up) > 90) { _insideRot = 180; }
            else { _insideRot = 0; }

            if (rotateCharactersAlongSpline) {
                _characterRot = Quaternion.LookRotation(_up - _tan);
                _characterRot *= Quaternion.Euler(_insideRot, 90, 0);
            }
            else {
                _characterRot = Quaternion.identity;
            }

            //Customise rotation in inspector
            _characterRot *= Quaternion.Euler(xRot, yRot, zRot);

            Matrix4x4 matrix = Matrix4x4.TRS(_pos, _characterRot, Vector3.one);

            //4 vertices for every character
            for (int j = 0; j < 4; j++) {
                _verts[_charInfo.vertexIndex + j] -= _charMidBaseline;

                //Apply transformation matrix
                _verts[_charInfo.vertexIndex + j] = matrix.MultiplyPoint(_verts[_charInfo.vertexIndex + j]);
            }
        }

        //Update text
        textComp.UpdateVertexData();
    }
}
