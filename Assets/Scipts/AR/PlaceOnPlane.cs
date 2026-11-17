using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
public class PlaceOnPlane : MonoBehaviour
{
public ARRaycastManager raycastManager; // XR Origin
public GameObject objectToPlace; // the prefab to place
private GameObject placedObject;
private List<ARRaycastHit> hits = new List<ARRaycastHit>();
public bool HasPlacedObject => placedObject != null;
void Update()
{
if (!TryGetTap(out Vector2 tapPosition)) return;
if (IsTapOnUI()) return;
// tap on an object with a TestInfo: show its definition
Ray ray = Camera.main.ScreenPointToRay(tapPosition);
if (Physics.Raycast(ray, out RaycastHit hit))
{
TestInfo info = hit.collider.GetComponentInParent<TestInfo>();
if (info != null)
{
InfoPanel.instance.Show(info);
return;
}
}
// otherwise place or move the object on a real surface
if (raycastManager.Raycast(tapPosition, hits,TrackableType.PlaneWithinPolygon))
{
Pose hitPose = hits[0].pose;
if (placedObject == null)
placedObject = Instantiate(objectToPlace, hitPose.position,hitPose.rotation);
else
placedObject.transform.position = hitPose.position;
}
}

public void RemovePlacedObject()
{
if (placedObject != null) Destroy(placedObject);
InfoPanel.instance.Hide();
}
bool TryGetTap(out Vector2 position)
{
position = Vector2.zero;
if (Input.touchCount == 1 && Input.GetTouch(0).phase == TouchPhase.Began)
{
position = Input.GetTouch(0).position;
return true;
}
if (Input.touchCount == 0 && Input.GetMouseButtonDown(0))
{
position = Input.mousePosition;
return true;
}
return false;
}
bool IsTapOnUI()
{
if (EventSystem.current == null) return false;
if (Input.touchCount > 0)
return
EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId);
return EventSystem.current.IsPointerOverGameObject();
}
}

