using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 贪吃蛇.Lesson3;

namespace 贪吃蛇.Lesson4
{
    /// <summary>
    /// 蛇身体类型
    /// </summary>
    enum E_SnakeBody_Type
    {
        /// <summary>
        /// 头
        /// </summary>
        Head,
        /// <summary>
        /// 身体
        /// </summary>
        Body
    }
    class SnakeBody : GameObject
    {
        E_SnakeBody_Type type;
        public SnakeBody(int x, int y, E_SnakeBody_Type type)
        {
            pos = new Position(x, y);
            this.type = type;
        }
        public override void Draw()
        {
            Console.SetCursorPosition(pos.x, pos.y); 
            Console.ForegroundColor = type == E_SnakeBody_Type.Head ? ConsoleColor.Yellow : ConsoleColor.Green;
            Console.Write(type == E_SnakeBody_Type.Head ? "●" : "◎");
        }
    }
}
