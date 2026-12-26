using UnityEngine;
using System.Collections.Generic;

public partial class EverlingView
{
    GUISkin amber;
    GUIStyle wood, inset, honey;
    readonly List<Texture2D> varnish=new();

    static Color Ink(string hex){
        ColorUtility.TryParseHtmlString("#"+hex,out var c);
        return c;
    }

    // Nine-slice bevels retain their highlights and clipped corners at any panel size.
    Texture2D Carve(int type){
        bool board=type==0, dark=type==4;
        int w=board?256:80,h=board?192:40;
        var map=new Texture2D(w,h,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
        varnish.Add(map);
        Color edge=Ink("401B27"),rim=Ink("923E22"),shine=Ink("FFD578");
        Color top=Ink(board?"99452A":dark?"502025":type==2?"FFDB68":type==3?"EFA53A":"FFC046");
        Color bottom=Ink(board?"622831":dark?"6F3229":type==3?"D67324":"F28C1D");
        for(int y=0;y<h;y++)for(int x=0;x<w;x++){
            int dx=Mathf.Min(x,w-1-x),dy=Mathf.Min(y,h-1-y);
            float d=Mathf.Min(Mathf.Min(dx,dy),(dx+dy-(board?10:8))*.7071f);
            float t=(float)y/h;
            Color c=Color.Lerp(bottom,top,t);
            if(board){
                float wave=y+1.7f*Mathf.Sin(x*.044f+y*.07f)+.7f*Mathf.Sin(x*.096f);
                c*=1+.028f*Mathf.Sin(wave*.74f)+.018f*Mathf.Sin(wave*2.4f);
                if(wave%48<1.25f)c*=.77f;
                else if(wave%48<2.5f)c*=1.12f;
            }else if(!dark){
                if(t>.54f)c=Color.Lerp(c,shine,.25f);
                if(x-y*.36f>38 && x-y*.36f<44)c=Color.Lerp(c,Color.white,.10f);
            }
            c.a=1;
            if(d<0)c=Color.clear;
            else if(d<2)c=edge;
            else if(d<3)c=t>.45f?shine:rim;
            else if(d<5)c=t>.5f?rim:edge;
            else if(d<6)c=dark?rim:shine;
            else if(d<8 && !dark)c=t>.5f?top:rim;
            map.SetPixel(x,y,c);
        }
        map.Apply(false,true);
        return map;
    }

    Texture2D GoldSegment(){
        var tex=new Texture2D(24,12,TextureFormat.RGBA32,false);
        varnish.Add(tex);
        for(int y=0;y<12;y++)for(int x=0;x<24;x++){
            var color=Color.Lerp(Ink("DD7218"),Ink("FFD05B"),y/11f);
            if(y>=6 || x-y/2==9)color=Color.Lerp(color,Ink("FFF1B2"),.32f);
            if(y==0 || x==23)color=Ink("AC4921");
            if(y==11 || x==0)color=Ink("FFDF89");
            if((x==0 || x==23) && (y==0 || y==11))color=Color.clear;
            tex.SetPixel(x,y,color);
        }
        tex.Apply(false,true);
        return tex;
    }

    void MakeTheme(){
        amber=Instantiate(GUI.skin);
        var panel=Carve(0);
        var normal=Carve(1);
        var hover=Carve(2);
        var pressed=Carve(3);
        var well=Carve(4);
        var ivory=Ink("FFF0CE");
        void Decorate(GUIStyle s,Texture2D tex,Color color,int border){
            s.border=new RectOffset(border,border,border,border);
            foreach(var st in new[]{s.normal,s.hover,s.active,s.focused,s.onNormal,s.onHover,s.onActive,s.onFocused}){
                st.background=tex;
#if UNITY_EDITOR
                st.scaledBackgrounds=System.Array.Empty<Texture2D>();
#endif
                st.textColor=color;
            }
        }
        wood=new GUIStyle();
        Decorate(wood,panel,ivory,14);
        inset=new GUIStyle();
        Decorate(inset,well,ivory,9);
        honey=new GUIStyle();
        Decorate(honey,GoldSegment(),ivory,2);
        Decorate(amber.box,panel,ivory,11);
        amber.box.alignment=TextAnchor.MiddleCenter;
        amber.box.padding=new RectOffset(10,10,5,5);
        amber.label.normal.textColor=ivory;
        amber.label.richText=false;
        Decorate(amber.textField,well,ivory,10);
        amber.textField.fontSize=14;
        amber.textField.padding=new RectOffset(11,11,5,5);
        amber.textField.alignment=TextAnchor.MiddleLeft;
        amber.textField.wordWrap=false;
        amber.textField.clipping=TextClipping.Clip;
        amber.settings.cursorColor=ivory;
        amber.settings.selectionColor=Ink("B9632F");
        var button=amber.button;
        Decorate(button,normal,Ink("512322"),10);
        button.hover.background=hover;
        button.active.background=pressed;
        button.onNormal.background=button.onHover.background=well;
        button.onNormal.textColor=button.onHover.textColor=shineColor;
        button.fontStyle=FontStyle.Bold;
        button.fontSize=12;
        button.padding=new RectOffset(7,7,6,6);
        button.alignment=TextAnchor.MiddleCenter;
        Decorate(amber.horizontalSlider,well,ivory,5);
        amber.horizontalSlider.fixedHeight=20;
        amber.horizontalSlider.padding=new RectOffset(4,4,0,0);
        Decorate(amber.horizontalSliderThumb,GoldSegment(),ivory,2);
        amber.horizontalSliderThumb.fixedWidth=24;
        amber.horizontalSliderThumb.fixedHeight=20;
        amber.horizontalSliderThumb.overflow=new RectOffset();
        Decorate(amber.horizontalScrollbar,well,ivory,7);
        Decorate(amber.horizontalScrollbarThumb,normal,ivory,7);
        Decorate(amber.verticalScrollbar,well,ivory,7);
        Decorate(amber.verticalScrollbarThumb,normal,ivory,7);
    }

    static readonly Color shineColor=Ink("FFDA82");
    void Wood(Rect rect){
        if(Event.current.type==EventType.Repaint)wood.Draw(rect,false,false,false,false);
    }
    void DropTheme(){
        foreach(var tex in varnish)Destroy(tex);
        if(amber)Destroy(amber);
    }
}
