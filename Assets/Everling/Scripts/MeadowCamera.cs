using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class MeadowCamera : MonoBehaviour
{
    public enum Mode { Island, Follow, Free, Cinema, Cottage, Eyes, Atlas, Human }
    public Mode mode;
    public bool hidden, reading;
    public Transform subject, eyes;
    Mode previous=Mode.Island;
    Renderer[] self;
    float lookX, lookY, clip, fov;
    bool inEyes;
    public bool inside, expandedWorld;
    public bool cutaway => expandedWorld && mode!=Mode.Eyes && mode!=Mode.Atlas && (mode==Mode.Human?visitorInside:inside || mode==Mode.Cottage);
    Camera lens;
    Vector3 focus, free;
    float yaw, pitch = 32, zoom = 6.45f, size;
    Quaternion angle;

    public Vector3 islandCenter,atlasCenter;
    public float atlasZoom;
    public bool visitorInside;
    public int count;
    public Transform human;
    public float Heading=>yaw;
    public Vector3 center=>mode==Mode.Human?human.position:mode==Mode.Free?free:mode==Mode.Atlas?atlasCenter:
        mode==Mode.Cottage?Vector3.zero:mode==Mode.Follow || mode==Mode.Eyes?subject.position:islandCenter;
    public bool sailing,hasAnnex,showRooms;
    public Vector2 touchMove;
    public bool blockDrag;
    float prevPinch;

    public void ToggleEyes(){
        if(mode==Mode.Eyes) mode=previous;
        else {previous=mode; mode=Mode.Eyes;}
    }

    public void ToggleCottage(){
        if(!expandedWorld) return;
        showRooms=false;
        mode=mode==Mode.Cottage?Mode.Island:Mode.Cottage;
        zoom=10.6f;
    }

    public void CycleMode(){
        showRooms=false;
        if(mode!=Mode.Eyes) previous=mode;
        mode = (int)mode>=(int)Mode.Eyes ? Mode.Island :
            (!expandedWorld && mode==Mode.Cinema ? Mode.Eyes : (Mode)((int)mode+1));
        free = focus;
        zoom = mode == Mode.Follow ? 3.1f : expandedWorld?10.6f:6.45f;
    }

    Vector2 OrbitDelta(){
        var mouse = Mouse.current;
        if(!reading && mouse != null && mouse.rightButton.isPressed)
            return mouse.delta.ReadValue();
        var touch = Touchscreen.current;
        if(!reading && !blockDrag && touch != null){
            int active = 0;
            Vector2 delta = Vector2.zero;
            foreach(var t in touch.touches){
                if(!t.press.isPressed) continue;
                active++;
                delta = t.delta.ReadValue();
            }
            if(active == 1) return delta;
        }
        return Vector2.zero;
    }

    float PinchDelta(){
        var touch = Touchscreen.current;
        if(reading || touch == null){ prevPinch = 0; return 0; }
        Vector2 p0 = Vector2.zero, p1 = Vector2.zero;
        int count = 0;
        foreach(var t in touch.touches){
            if(!t.press.isPressed) continue;
            if(count == 0) p0 = t.position.ReadValue();
            else if(count == 1) p1 = t.position.ReadValue();
            count++;
        }
        if(count != 2){ prevPinch = 0; return 0; }
        float dist = Vector2.Distance(p0, p1);
        float diff = prevPinch > 0 ? dist - prevPinch : 0;
        prevPinch = dist;
        return diff;
    }
    public void LookAtIsland(Vector3 x){
        islandCenter=x;
        mode=Mode.Island;
        zoom=13;
    }

    void Awake()
    {
        lens = GetComponent<Camera>();
        clip=lens.nearClipPlane; fov=lens.fieldOfView;
        size = zoom = lens.orthographicSize;
        angle = transform.rotation;
    }

    void LateUpdate()
    {
        float dt = Time.unscaledDeltaTime;
        var keys = Keyboard.current;
        if (keys != null && !reading) {
            if (keys.hKey.wasPressedThisFrame) hidden = !hidden;
            if(keys.vKey.wasPressedThisFrame) ToggleEyes();
            if(keys.cKey.wasPressedThisFrame) ToggleCottage();
            if (keys.tabKey.wasPressedThisFrame) CycleMode();
            if (mode == Mode.Free) {
                Vector3 dir = new Vector3((keys.dKey.isPressed?1:0)-(keys.aKey.isPressed?1:0)+touchMove.x,0,
                    (keys.wKey.isPressed?1:0)-(keys.sKey.isPressed?1:0)+touchMove.y);
                free+=Quaternion.Euler(0,yaw,0)*dir*dt*7;
                free.z=Mathf.Clamp(free.z,-25,25);
                free.x=Mathf.Clamp(free.x,-25,25);
            }
        } else if (mode == Mode.Free && !reading && touchMove.sqrMagnitude > .01f) {
            Vector3 dir = new Vector3(touchMove.x, 0, touchMove.y);
            free += Quaternion.Euler(0, yaw, 0) * dir * dt * 7;
        }
        var mouse = Mouse.current;
        var orbit = OrbitDelta();
        float pinch = PinchDelta();
        if(mode==Mode.Human || mode==Mode.Atlas){
            if(inEyes){
                foreach(var r in self)if(r)r.forceRenderingOff=false;
                inEyes=false;
            }
            if(mode==Mode.Atlas){
                lens.orthographic=true;
                lens.nearClipPlane=clip;
                lens.orthographicSize=Mathf.Max(atlasZoom,atlasZoom*1.3f/lens.aspect);
                transform.SetPositionAndRotation(atlasCenter+Vector3.up*140,Quaternion.Euler(90,0,0));
            }else{
                if(orbit.sqrMagnitude>0){
                    yaw+=orbit.x*.23f;pitch=Mathf.Clamp(pitch-orbit.y*.18f,19,66);
                }
                lens.orthographic=false;lens.nearClipPlane=.06f;lens.fieldOfView=58;
                var rot=Quaternion.Euler(visitorInside?Mathf.Max(52,pitch):pitch,yaw,0);
                transform.SetPositionAndRotation(human.position+Vector3.up*.86f-rot*Vector3.forward*4.8f,rot);
            }
            return;
        }
        if(!inEyes && mode!=Mode.Eyes){lens.orthographic=true;lens.nearClipPlane=clip;lens.fieldOfView=fov;}
        if(inEyes!=(mode==Mode.Eyes)){
            inEyes=mode==Mode.Eyes;
            lens.orthographic=!inEyes;
            lens.nearClipPlane=inEyes?.035f:clip;
            lens.fieldOfView=inEyes?76:fov;
            self??=subject.GetComponentsInChildren<Renderer>(true);
            foreach(var r in self)if(r && r.transform.parent.name!="Hand tool")r.forceRenderingOff=inEyes;
            lookX=lookY=0;
        }
        if(inEyes){
            if(orbit.sqrMagnitude>0){
                lookX=Mathf.Clamp(lookX+orbit.x*.22f,-155,155);
                lookY=Mathf.Clamp(lookY-orbit.y*.22f,-70,62);
            }else{
                lookX=Mathf.MoveTowards(lookX,0,dt*125);
                lookY=Mathf.MoveTowards(lookY,0,dt*100);
            }
            Vector3 gaze=-subject.forward;
            float heading=Mathf.Atan2(gaze.x,gaze.z)*Mathf.Rad2Deg;
            float tilt=Mathf.Asin(Mathf.Clamp(gaze.y,-1,1))*Mathf.Rad2Deg;
            var pose=Quaternion.Euler(8-tilt*.55f+lookY,heading+lookX,0);
            transform.SetPositionAndRotation(eyes.position,pose);
            return;
        }
        if (!reading) {
            float scroll = mouse != null ? mouse.scroll.ReadValue().y * .006f : 0;
            zoom = Mathf.Clamp(zoom - scroll - pinch * .025f, 2.1f, 18);
            if (orbit.sqrMagnitude > 0) {
                yaw += orbit.x*.23f;
                pitch = Mathf.Clamp(pitch-orbit.y*.18f,18,75);
            }
        }
        if (mode == Mode.Cinema) yaw += dt*4;
        Vector3 target = mode == Mode.Free ? free : mode == Mode.Follow ? subject.position : mode==Mode.Cottage?Vector3.zero:islandCenter;
        if(sailing && mode==Mode.Island && islandCenter==Vector3.zero)target=subject.position;
        bool room=cutaway && (islandCenter==Vector3.zero || mode==Mode.Cottage || mode==Mode.Follow) && mode!=Mode.Free && mode!=Mode.Cinema;
        if(room && mode!=Mode.Follow) target=hasAnnex?new Vector3(-2.3f,.14f,8.7f):new Vector3(-3,.14f,6.4f);
        float desired=room ? (mode==Mode.Follow ? 3.1f : hasAnnex?Mathf.Max(6.95f,6.6f/lens.aspect):Mathf.Max(4.65f,5.4f/lens.aspect)) :
            (mode==Mode.Island && expandedWorld ? zoom*Mathf.Max(1,1.4f/lens.aspect) : zoom);
        float ease = 1-Mathf.Exp(-6*dt);
        focus = Vector3.Lerp(focus,target,ease);
        angle = Quaternion.Slerp(angle,room?Quaternion.Euler(hasAnnex?52:37,0,0):Quaternion.Euler(pitch,yaw,0),ease);
        size = Mathf.Lerp(size,desired,ease);
        lens.orthographicSize = size;
        transform.SetPositionAndRotation(focus+Vector3.up*.68f-angle*Vector3.forward*31,angle);
    }
}
