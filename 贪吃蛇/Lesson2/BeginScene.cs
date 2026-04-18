using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 贪吃蛇.Lesson1;

namespace 贪吃蛇.Lesson2
{
    
    class BeginScene : BeginOrEndBaseScene
    {
        public BeginScene()
        {
            strTitle = "贪吃蛇";
            strOne = "开始游戏";
        }
        public override void EnterJDoSomething()
        {
            //按J键实现的逻辑
            if (nowSelIndex == 0)
            {
                //进入游戏场景
                Game.ChangeScene(E_SceneType.Game);
            }
            else
            {
                //退出游戏
                Environment.Exit(0);
            }
        }
    }
}
