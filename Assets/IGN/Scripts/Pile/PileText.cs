using UnityEngine;
using System.Collections;
using TMPro;

public class PileText : MonoBehaviour
{
    [Header("Physics Settings")]
    [SerializeField] private float mass = 1f;
    [SerializeField] private float drag = 0.5f;
    [SerializeField] private float angularDrag = 0.05f;
    [SerializeField] private float gravityScale = 1f;
    [SerializeField] private bool simulatePhysics = true;
	[SerializeField] private int enablePhysicsDelayFrames = 1;
    
    [Header("Collider Settings")]
    [SerializeField] private bool useExactBounds = true;
    
    [Header("Break Settings")]
    [SerializeField] private bool breakOnStart = true;
    [SerializeField] private KeyCode breakKey = KeyCode.Space;
    
    [Header("Character Scripts")]
    [SerializeField] private MonoBehaviour[] scriptsToAddToCharacters;
    
    private TextMeshPro textMeshPro;
    private bool hasBroken = false;
    
    void Start()
    {
        // Get the TextMeshPro component
        textMeshPro = GetComponent<TextMeshPro>();
        
        if (textMeshPro == null)
        {
            Debug.LogError("PileText script requires a TextMeshPro component on the same GameObject!");
            return;
        }
        
        if (breakOnStart)
        {
            BreakTextIntoPieces();
        }
    }
    
    void Update()
    {
        // Break text when specified key is pressed
        if (!hasBroken && Input.GetKeyDown(breakKey))
        {
            BreakTextIntoPieces();
        }
    }
    
    public void BreakTextIntoPieces()
    {
        if (hasBroken || textMeshPro == null) return;
        
        hasBroken = true;
        
        // Get the text content
        string text = textMeshPro.text;
        
        // Ensure mesh data is up-to-date so character positions are accurate
        textMeshPro.ForceMeshUpdate();
        
        // Create individual GameObjects for each character
        for (int i = 0; i < text.Length; i++)
        {
            char character = text[i];
            
            // Skip whitespace characters
            if (char.IsWhiteSpace(character)) continue;
            
            CreateCharacterGameObject(character, i);
        }
        
        // Hide the original TextMeshPro
        textMeshPro.enabled = false;
    }
    
    private void CreateCharacterGameObject(char character, int index)
    {
        // Create a new GameObject for this character
        GameObject charObject = new GameObject($"Char_{index}_{character}");
        
        // Parent first using local space, so we can place using original local geometry
        charObject.transform.SetParent(transform, false);

        // Position this character exactly where it was rendered in the original TextMeshPro (local space)
        Vector3 originalLocalCenter = Vector3.zero;
        if (textMeshPro != null && textMeshPro.textInfo != null && index < textMeshPro.textInfo.characterCount)
        {
            TMP_CharacterInfo originalCharInfo = textMeshPro.textInfo.characterInfo[index];
            if (originalCharInfo.isVisible)
            {
                Vector3 localBL = originalCharInfo.bottomLeft;
                Vector3 localTR = originalCharInfo.topRight;
                originalLocalCenter = (localBL + localTR) * 0.5f;
            }
        }
        charObject.transform.localPosition = originalLocalCenter;
        charObject.transform.localRotation = Quaternion.identity;
        charObject.transform.localScale = Vector3.one;
        
        // Add TextMeshPro component for the individual character
        TextMeshPro charTextMesh = charObject.AddComponent<TextMeshPro>();
        charTextMesh.text = character.ToString();
        charTextMesh.fontSize = textMeshPro.fontSize;
        charTextMesh.color = textMeshPro.color;
        charTextMesh.font = textMeshPro.font;
        charTextMesh.alignment = textMeshPro.alignment;
        charTextMesh.enableAutoSizing = textMeshPro.enableAutoSizing;
        charTextMesh.fontSizeMin = textMeshPro.fontSizeMin;
        charTextMesh.fontSizeMax = textMeshPro.fontSizeMax;
        charTextMesh.enableKerning = textMeshPro.enableKerning;
        charTextMesh.extraPadding = textMeshPro.extraPadding;
        charObject.layer = gameObject.layer;

        // After setting text properties, update mesh and correct any offset so it matches the original quad center exactly
        charTextMesh.ForceMeshUpdate();
        TMP_TextInfo newTextInfo = charTextMesh.textInfo;
        if (newTextInfo != null && newTextInfo.characterCount > 0)
        {
            TMP_CharacterInfo newCharInfo = newTextInfo.characterInfo[0];
            if (newCharInfo.isVisible)
            {
                Vector3 newLocalBL = newCharInfo.bottomLeft;
                Vector3 newLocalTR = newCharInfo.topRight;
                Vector3 newLocalCenter = (newLocalBL + newLocalTR) * 0.5f;
                charObject.transform.localPosition = originalLocalCenter - newLocalCenter;
            }
        }
        
        // Add Rigidbody2D
		Rigidbody2D rb = charObject.AddComponent<Rigidbody2D>();
        rb.mass = mass;
        rb.linearDamping = drag;
        rb.angularDamping = angularDrag;
        rb.gravityScale = gravityScale;
		// Delay physics so initial placement matches exactly before gravity acts
		rb.simulated = false;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation; // Prevent rotation
		if (enablePhysicsDelayFrames <= 0)
		{
			rb.simulated = simulatePhysics;
		}
		else
		{
			StartCoroutine(EnablePhysicsDelayed(rb));
		}
        
        // Add BoxCollider2D
        BoxCollider2D collider = charObject.AddComponent<BoxCollider2D>();
        
        if (useExactBounds)
        {
            // Calculate the actual bounding box size of the character
            charTextMesh.ForceMeshUpdate();
            
            // Get the mesh info to calculate exact character bounds
            TMP_TextInfo textInfo = charTextMesh.textInfo;
            if (textInfo != null && textInfo.characterCount > 0)
            {
                TMP_CharacterInfo charInfo = textInfo.characterInfo[0];
                if (charInfo.isVisible)
                {
                    // Calculate collider from the character's rendered quad vertices for exact visible bounds
                    int materialIndex = charInfo.materialReferenceIndex;
                    int vertexIndex = charInfo.vertexIndex;
                    Vector3[] vertices = textInfo.meshInfo[materialIndex].vertices;

                    Vector3 v0 = vertices[vertexIndex + 0]; // BL
                    Vector3 v1 = vertices[vertexIndex + 1]; // TL
                    Vector3 v2 = vertices[vertexIndex + 2]; // TR
                    Vector3 v3 = vertices[vertexIndex + 3]; // BR

                    float minX = Mathf.Min(Mathf.Min(v0.x, v1.x), Mathf.Min(v2.x, v3.x));
                    float maxX = Mathf.Max(Mathf.Max(v0.x, v1.x), Mathf.Max(v2.x, v3.x));
                    float minY = Mathf.Min(Mathf.Min(v0.y, v1.y), Mathf.Min(v2.y, v3.y));
                    float maxY = Mathf.Max(Mathf.Max(v0.y, v1.y), Mathf.Max(v2.y, v3.y));

                    float charWidth = maxX - minX;
                    float charHeight = maxY - minY;

                    collider.size = new Vector2(charWidth, charHeight);
                    collider.offset = new Vector2((minX + maxX) * 0.5f, (minY + maxY) * 0.5f);
                }
                else
                {
                    // Fallback to textBounds if not visible for any reason
                    Bounds textBounds = charTextMesh.textBounds;
                    collider.size = new Vector2(textBounds.size.x, textBounds.size.y);
                }
            }
            else
            {
                // Fallback to textBounds if character info is not available
                Bounds textBounds = charTextMesh.textBounds;
                collider.size = new Vector2(textBounds.size.x, textBounds.size.y);
            }
        }
        else
        {
            // Use a default size
            collider.size = new Vector2(0.5f, 0.8f);
        }
        
        // Add specified scripts to the character GameObject
        if (scriptsToAddToCharacters != null && scriptsToAddToCharacters.Length > 0)
        {
            foreach (MonoBehaviour script in scriptsToAddToCharacters)
            {
                if (script != null)
                {
                    // Add the same type of script to the character GameObject
                    charObject.AddComponent(script.GetType());
                }
            }
        }
        
        // Already parented above for correct local positioning
    }
    
    // Public method to break text programmatically
    public void BreakText()
    {
        BreakTextIntoPieces();
    }

	private IEnumerator EnablePhysicsDelayed(Rigidbody2D rb)
	{
		for (int i = 0; i < enablePhysicsDelayFrames; i++)
		{
			yield return null;
		}
		rb.simulated = simulatePhysics;
	}
}
