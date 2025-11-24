using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;

[ExecuteAlways]
public class CanvasSwitcher : MonoBehaviour
{
    [SerializeField] private int DefaultIndex = 0;
    public int ActiveIndex => _ActiveIndex;
    private int _ActiveIndex = -1;

    void Start()
    {
        SetActiveIndex(DefaultIndex);
    }

    private void Update()
    {
        _EditorRefresh();
    }

    /*
    Editor Only:
    Hide Child Switcher elements that are not currently selected in editor
    */
    private void _EditorRefresh()
    {
#if UNITY_EDITOR

        if (Application.isPlaying) return;
        
        if (Selection.activeGameObject)
        {
            var selectedTranform = Selection.activeGameObject.transform;
            if (selectedTranform.IsChildOf(this.transform) && selectedTranform != this.transform)
            {
                // Itterate switcher's children
                for (int i = 0; i < transform.childCount; i++)
                {
                    // Get Children
                    var childTransform = transform.GetChild(i);
                    bool selected = Selection.activeGameObject == childTransform.gameObject
                    || selectedTranform.IsChildOf(childTransform);
                    childTransform.gameObject.SetActive(selected);
                }
                return;
            }
            if (Selection.activeGameObject.transform == this.transform)
            {
                this.SetActiveIndex(DefaultIndex);
            }
        }

        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(i == DefaultIndex);
        }
#endif
    }

    private void _Refresh()
    {
        if (Application.isPlaying)
        {
            for (int i = 0; i < transform.childCount; i++)
            {
                transform.GetChild(i).gameObject.SetActive(i == _ActiveIndex);
            }
        }
    }

    public void SetActiveIndex(int newIndex)
    {
        _ActiveIndex = newIndex;
        _Refresh();
    }

    public void SwitchToObject(GameObject targetObj)
    {
        if (targetObj.transform.parent == this.gameObject.transform)
        {
            int newIndex = targetObj.transform.GetSiblingIndex();
            SetActiveIndex(newIndex);
        }
    }

}
