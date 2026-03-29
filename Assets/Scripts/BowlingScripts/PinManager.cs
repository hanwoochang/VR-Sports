using UnityEngine;

public class PinManager : MonoBehaviour
{
    public GameObject pinPrefab;
    public Vector3 startPosition = new Vector3(0, 0.05f, 19f);
    public float rowSpacing = 0.4f;
    public float columnSpacing = 0.3f;

    void Start()
    {
        PlacePins();
    }

    void PlacePins()
    {
        int pinIndex = 0;
        for (int row = 0; row < 4; row++) // 4มู
        {
            int pinsInRow = row + 1;
            float zOffset = row * rowSpacing;
            float startX = -columnSpacing * row / 2f;

            for (int i = 0; i < pinsInRow; i++)
            {
                float xOffset = startX + i * columnSpacing;
                Vector3 pos = startPosition + new Vector3(xOffset, 0, zOffset);
                Instantiate(pinPrefab, pos, Quaternion.identity);
                pinIndex++;
            }
        }
    }
}
