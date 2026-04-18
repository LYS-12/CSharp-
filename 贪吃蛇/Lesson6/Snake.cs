using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 贪吃蛇.Lesson3;
using 贪吃蛇.Lesson4;
using 贪吃蛇.Lesson5;

namespace 贪吃蛇.Lesson6
{
    #region Lesson7
    /// <summary>
    /// 蛇的移动方向
    /// </summary>
    enum E_MoveDFir
    {
        /// <summary>
        /// 上
        /// </summary>
        Up,
        /// <summary>
        /// 下
        /// </summary>
        Down,
        /// <summary>
        /// 左
        /// </summary>
        Left,
        /// <summary>
        /// 右
        /// </summary>
        Right
    }

    #endregion
    class Snake : IDraw
    {

        SnakeBody[] bodys;
        //来记录蛇的长度
        int nowNum;
        //当前移动的方向
        E_MoveDFir dir;
        public Snake(int x, int y)
        {
            //粗暴的声明200个空间 游戏中 蛇的长度不可能超过200
            bodys = new SnakeBody[200];

            bodys[0] = new SnakeBody(x, y, E_SnakeBody_Type.Head);
            nowNum = 1;

            dir = E_MoveDFir.Right;
        }
        public void Draw()
        {
            //画一节一节的身体
            for (int i = 0; i < nowNum; i++)
            {
                bodys[i].Draw();
            }
        }

        #region Lesson7 蛇的移动
        public void Move()
        {
            //移动前
            //擦除最后一个位置
            //擦屁股
            SnakeBody lastBody = bodys[nowNum - 1];
            Console.SetCursorPosition(lastBody.pos.x, lastBody.pos.y);
            Console.Write("  ");
            //在蛇头移动之前 先把身体的每一节都往前挪动一格  从后往前挪
            for (int i =nowNum-1;i>0;i--)
            {
               bodys[i].pos = bodys[i - 1].pos;
            }

            //再动
            switch (dir)
            {
                case E_MoveDFir.Up:
                    --bodys[0].pos.y;
                    break;
                case E_MoveDFir.Down:
                    ++bodys[0].pos.y;
                    break;
                case E_MoveDFir.Left:
                    bodys[0].pos.x -= 2;
                    break;
                case E_MoveDFir.Right:
                    bodys[0].pos.x += 2;
                    break;
            }

        }

        #endregion

        #region Lesson8 改变方向
        public void ChangeDir(E_MoveDFir dir)
        {
            //只有头部的时候 可以直接左转右 右转左 上转上 下转下
            //有身体的时候不能直接转
            if (dir == this.dir ||
                nowNum > 1 &&
                (this.dir == E_MoveDFir.Left && dir == E_MoveDFir.Right ||
                 this.dir == E_MoveDFir.Right && dir == E_MoveDFir.Left ||
                 this.dir == E_MoveDFir.Up && dir == E_MoveDFir.Down ||
                 this.dir == E_MoveDFir.Down && dir == E_MoveDFir.Up))
            {
                return;
            }
            //只要没有return就记录外面传入的方向 之后就会按照这个方向移动
            this.dir = dir;
        }

        #endregion

        #region Lesson9 撞墙撞身体结束逻辑
        public bool CheckEnd(Map map)
        {
            //是否和墙体重合
            for (int i = 0; i < map.walls.Length; i++)
            {
                if (bodys[0].pos == map.walls[i].pos)
                {
                    return true;
                }
            }

            for (int i = 1; i < nowNum; i++)
            {
                if (bodys[0].pos == bodys[i].pos)
                {
                    return true;
                }
            }
            return false;
        }
        #endregion

        #region Lesson10 吃食物相关
        //通过传入一个位置来判断是不是和蛇身体重合  如果重合了 就不能把食物放在这个位置
        public bool CheckSamePos(Position p)
        {
            for (int i = 0; i < nowNum; i++)
            {
               if(bodys[i].pos == p)
                {
                    return true;
                }
            }
            return false;
        }

        public void CheckEatFood(Food food)
        {
            //如果头部和食物重合了 就吃掉食物
            if (bodys[0].pos == food.pos)
            {
                //吃掉食物 让身体增加一节 重新生成食物
                food.RandomPos(this);

                //增加身体
                AddBody();
            }
        }
        #endregion

        #region Lesson11 长身体
        public void AddBody()
        {
            SnakeBody frontBody = bodys[nowNum - 1];
           //先长
            bodys[nowNum] = new SnakeBody(frontBody.pos.x, frontBody.pos.y, E_SnakeBody_Type.Body);
           //再加长度
            ++nowNum;
         
           
        }   
        #endregion

    }
}