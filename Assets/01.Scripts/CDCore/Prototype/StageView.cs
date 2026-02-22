using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace TS
{
    public class StageView : MonoBehaviour
    {
        // 스테이지 배경
        public Parallax ground;
        public Parallax tree;
        public Parallax mt;
        public Parallax sky;
        //public Parallax sun;

        //public void SetStageSprite(StageGameData gameData)
        //{
        //    ground.UpdateSprite(Resources.Load<Sprite>(gameData.Layer1SpritePath));
        //    tree.UpdateSprite(Resources.Load<Sprite>(gameData.Layer2SpritePath));
        //    mt.UpdateSprite(Resources.Load<Sprite>(gameData.Layer3SpritePath));
        //    sky.UpdateSprite(Resources.Load<Sprite>(gameData.Layer4SpritePath));
        //    //sun.UpdateSprite(Resources.Load<Sprite>(gameData.SunSpritePath));
        //}

        public void SetUp(GameObject _target, Vector2 _startPosition)
        {
            ground.SetUp(_target, _startPosition.x);
            tree.SetUp(_target, _startPosition.x);
            mt.SetUp(_target, _startPosition.x);
            sky.SetUp(_target, _startPosition.x);   
        }

        public void ShowParallax()
        {
            ResetParallaxPosition();
            ground.gameObject.SetActive(true);
            tree.gameObject.SetActive(true);
            mt.gameObject.SetActive(true);
            sky.gameObject.SetActive(true);
            //sun.gameObject.SetActive(true);
        }

        public void OnParallax()
        {
            ground.StartParallax();
            tree.StartParallax();
            mt.StartParallax();
            sky.StartParallax();
            //sun.StartParallax();
        }
        public void ResetParallaxPosition()
        {
            ground.ResetPosition();
            tree.ResetPosition();
            mt.ResetPosition();
            sky.ResetPosition();
        }

        public void OffParallax()
        {
            ground.StopParallax();
            tree.StopParallax();
            mt.StopParallax();
            sky.StopParallax();
            //sun.StopParallax();
        }

        public void HideParallax()
        {
            ground.gameObject.SetActive(false);
            tree.gameObject.SetActive(false);
            mt.gameObject.SetActive(false);
            sky.gameObject.SetActive(false);
            //sun.gameObject.SetActive(false);
            
        }
    }
}
