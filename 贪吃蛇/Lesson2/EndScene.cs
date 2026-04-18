using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 贪吃蛇.Lesson1;

namespace 贪吃蛇.Lesson2
{
    class EndScene : BeginOrEndBaseScene
    {
        public EndScene()
        {
            strTitle = "结束游戏";
            strOne = "回到开始界面";
        }
        public override void EnterJDoSomething()
        {
            //按J键实现的逻辑
            if (nowSelIndex == 0)
            {
                //进入游戏场景
                Game.ChangeScene(E_SceneType.Begin);
            }
            else
            {
                //退出游戏
                Environment.Exit(0);
            }
        }
    }
}
