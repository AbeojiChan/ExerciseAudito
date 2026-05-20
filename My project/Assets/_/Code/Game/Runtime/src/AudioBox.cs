using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class AudioBox : MonoBehaviour
{
    #region Public

   
    public AudioSource m_instrumentSource;
    public float m_maxVolume = 1f;

    public Transform m_fillTransform;

    public float m_maxVisualHeight = 1f;

    public float m_riseSpeed = 2f;
    public float m_drainSpeed = 1.5f;

    #endregion


    #region Unity API

    void Start()
    {
        if (m_instrumentSource != null)
        {
            m_instrumentSource.volume = 0f;
            m_instrumentSource.loop = true;

            if (!m_instrumentSource.isPlaying)
            {
                m_instrumentSource.Play();
            }
        }

        SetJaugeHeight(0f);
    }

    void Update()
    {
        if (Mathf.Approximately(Time.timeScale, 0f)) return;

        if (_isBeingTouchedThisFrame)
        {
            _currentVolume = Mathf.MoveTowards(_currentVolume, m_maxVolume, m_riseSpeed * Time.deltaTime);
        }
        else
        {
            _currentVolume = Mathf.MoveTowards(_currentVolume, 0f, m_drainSpeed * Time.deltaTime);
        }

        if (m_instrumentSource != null)
        {
            m_instrumentSource.volume = _currentVolume;
        }

        if (m_fillTransform != null)
        {
            float ratio = _currentVolume / m_maxVolume;
            SetJaugeHeight(ratio * m_maxVisualHeight);
        }

        _isBeingTouchedThisFrame = false;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.GetComponent<Rigidbody2D>() != null)
        {
            _isBeingTouchedThisFrame = true;
        }
    }

    #endregion


    #region Main API

    private void SetJaugeHeight(float height)
    {
        Vector3 localScale = m_fillTransform.localScale;
        localScale.y = height;
        m_fillTransform.localScale = localScale;
    }

    #endregion


    #region Private

    private bool _isBeingTouchedThisFrame = false;
    private float _currentVolume = 0f;

    #endregion
}