using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 贪吃蛇.Lesson2;

namespace 贪吃蛇.Lesson1
{
    /// <summary>
    /// 场景类型枚举
    /// </summary>
    enum E_SceneType
    {
        /// <summary>
        /// 开始游戏场景
        /// </summary>
        Begin,
        /// <summary>
        /// 游戏场景
        /// </summary>
        Game,
        /// <summary>
        /// 结束场景
        /// </summary>
        End
    }


    class Game
    {
        //游戏窗口的宽高
        public const int w = 80;
        public const int h = 20;
        //当前选中的场景
        public static ISceneUpdate nowscene;

        public Game()
        {
            Console.CursorVisible = false;
            Console.SetWindowSize(w, h);
            Console.SetBufferSize(w, h);
            ChangeScene(E_SceneType.Begin);
        }

        public void Start()
        {
            //游戏主循环 主要负责 游戏场景逻辑的更新
            while (true)
            {
                //判断当前场景是否为空 如果不为空就调用当前场景的更新方法
                if (nowscene != null)
                {
                    nowscene.Update();
                }
            }

        }
        static public void ChangeScene(E_SceneType type)
        {
            //切场景之前，应该把上一个场景的内容擦掉
            Console.Clear();
            switch (type)
            {
                case E_SceneType.Begin:
                    nowscene = new BeginScene();
                    break;
                case E_SceneType.Game:
                    nowscene = new GameScene();
                    break;
                case E_SceneType.End:
                    nowscene = new EndScene();
                    break;
            }
        }

    }

}
