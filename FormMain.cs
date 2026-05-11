using System.ComponentModel;
using System.Drawing.Printing;

namespace Chess
{
    //棋子枚举类型
    public enum Piece
    {
        无子 = 0,
        红车 = 1,红马 = 2,红相 = 3,红士 = 4,红帅 = 5,红炮 = 6,红卒 = 7,
        蓝车 = 8,蓝马 = 9,蓝象 = 10,蓝士 = 11,蓝将 = 12,蓝炮 = 13,蓝兵 = 14
    }
    //主窗口类
    public partial class FormMain : Form
    {
        //保存象棋棋盘的所有棋子值（棋盘共10行9列，但0行0列保留不用）
        private Piece[,] _chess = new Piece[11, 10];
        //保存棋盘（细框）的左上角坐标
        private Point _leftTop = new Point(60, 60);
        //保存棋盘格子的行高和列宽
        private int _rowHeight = 60;
        private int _colWidth = 60;
        //保存棋子半径
        private int _pieceR = 29;
        //保存拾起的棋子值（默认为“无子”，即目前没有拾起棋子）
        private Piece _pickChess = Piece.无子;
        //保存拾起棋子的行号和列号
        private int _pickRow = 0;
        private int _pickCol = 0;
        //保存落下棋子的行号和列号
        private int _dropRow = 0;
        private int _dropCol = 0;
        //保存当前鼠标所在点坐标
        private Point _curMousePoint = new Point(0, 0);
        //保存棋盘桌面位图
        private Bitmap _deskBmp = new Bitmap("desktop.jpg");
        //保存红蓝双方14钟棋子位图（为了与Piece枚举类型值对应，_pieceBmp[0]舍弃不用）
        private Bitmap[] _pieceBmp = new Bitmap[15];
        //自定义类方法：绘制棋盘
        public void DrawBoard(Graphics g)
        {
            //绘制棋盘桌面
            g.DrawImage(_deskBmp, new Point(0, 0));
            //创建粗画笔和细画笔
            Pen thickPen = new Pen(Color.Black, 6);
            Pen thinPen = new Pen(Color.Black, 2);
            //创建棋盘外围的粗框
            int gap = (int)(_rowHeight * 0.15);
            g.DrawRectangle(thickPen, new Rectangle(_leftTop.X - gap, _leftTop.Y - gap,
                                                    _colWidth * 8 + 2 * gap, _rowHeight * 9 + 2 * gap));
            //绘制棋盘的10条横线（10行）
            for (int row = 1; row <= 10; row++)
            {
                g.DrawLine(thinPen,
                           new Point(_leftTop.X, _leftTop.Y + _rowHeight * (row - 1)),
                           new Point(_leftTop.X + 8 * _colWidth, _leftTop.Y + _rowHeight * (row - 1)));

            }
            //绘制棋盘的9条竖线（9列）
            for (int col = 1; col <= 9; col++)
            {
                //绘制棋盘上半部分的竖线
                g.DrawLine(thinPen,
                    new Point(_leftTop.X + (col - 1) * _colWidth, _leftTop.Y),
                    new Point(_leftTop.X + (col - 1) * _colWidth, _leftTop.Y + _rowHeight * 4));

                //绘制棋盘下半部分的竖线
                g.DrawLine(thinPen,
                    new Point(_leftTop.X + (col - 1) * _colWidth, _leftTop.Y + _rowHeight * 5),
                    new Point(_leftTop.X + (col - 1) * _colWidth, _leftTop.Y + _rowHeight * 9));
            }
            //绘制连接楚河汉界左右两端的两条短竖线
            g.DrawLine(thinPen, new Point(_leftTop.X, _leftTop.Y + _rowHeight * 4),
                                new Point(_leftTop.X, _leftTop.Y + _rowHeight * 5));
            g.DrawLine(thinPen, new Point(_leftTop.X + 8 * _colWidth, _leftTop.Y + _rowHeight * 4),
                                new Point(_leftTop.X + 8 * _colWidth, _leftTop.Y + _rowHeight * 5));
            //绘制上方九宫格的交叉线
            g.DrawLine(thinPen, new Point(_leftTop.X + 3 * _colWidth, _leftTop.Y),
                                new Point(_leftTop.X + 5 * _colWidth, _leftTop.Y + 2 * _rowHeight));
            g.DrawLine(thinPen, new Point(_leftTop.X + 5 * _colWidth, _leftTop.Y),
                                new Point(_leftTop.X + 3 * _colWidth, _leftTop.Y + 2 * _rowHeight));
            //绘制下方九宫格的交叉线
            g.DrawLine(thinPen, new Point(_leftTop.X + 3 * _colWidth, _leftTop.Y + 7 * _rowHeight),
                                new Point(_leftTop.X + 5 * _colWidth, _leftTop.Y + 9 * _rowHeight));
            g.DrawLine(thinPen, new Point(_leftTop.X + 5 * _colWidth, _leftTop.Y + 7 * _rowHeight),
                                new Point(_leftTop.X + 3 * _colWidth, _leftTop.Y + 9 * _rowHeight));
            //书写“楚河”和“汉界”
            Font font1 = new Font("隶书", (float)(_rowHeight * 0.8), FontStyle.Regular, GraphicsUnit.Pixel);
            SolidBrush brush = new SolidBrush(Color.Black);
            g.DrawString("楚河", font1, brush, new Point(_leftTop.X + _colWidth, (int)(_leftTop.Y + _rowHeight * 4.1)));
            g.DrawString("汉界", font1, brush, new Point(_leftTop.X + _colWidth * 5, (int)(_leftTop.Y + _rowHeight * 4.1)));
            //书写行的数字编号
            Font font2 = new Font("黑体", (float)(_rowHeight * 0.6), FontStyle.Regular, GraphicsUnit.Pixel);
            for (int row = 1; row <= 10; row++)
            {
                g.DrawString(row.ToString(), font2, brush, new Point((int)(_leftTop.X + _colWidth * 8.6),
                                                                     (int)(_leftTop.Y - _rowHeight * 0.4 + _rowHeight * (row - 1))));
            }
            //书写列的数字编号
            string[] colNumber = new string[9] { "一", "二", "三", "四", "五", "六", "七", "八", "九" };
            Font font3 = new Font("黑体", (float)(_rowHeight * 0.5), FontStyle.Regular, GraphicsUnit.Pixel);
            for (int col = 1; col <= 9; col++)
            {
                g.DrawString(colNumber[col - 1], font3, brush, new Point((int)(_leftTop.X - _colWidth * 0.3 + _colWidth * (col - 1)),
                                                                         (int)(_leftTop.Y + _rowHeight * 9.6)));
            }
            //书写“蓝方”和“红方”
            g.DrawString("蓝方", font3, brush, new Point(_leftTop.X + 8 * _colWidth + 95, _leftTop.Y + (int)(2.2 * _rowHeight)));
            g.DrawString("红方", font3, brush, new Point(_leftTop.X + 8 * _colWidth + 95, _leftTop.Y + (int)(6.4 * _rowHeight)));
            //绘制棋盘第3行的炮营营地标志
            DrawCampMark(g, new Point(_leftTop.X + _colWidth * 1, _leftTop.Y + _rowHeight * 2), true, true);
            DrawCampMark(g, new Point(_leftTop.X + _colWidth * 7, _leftTop.Y + _rowHeight * 2), true, true);
            //绘制棋盘第4行的兵营营地标志
            DrawCampMark(g, new Point(_leftTop.X + _colWidth * 0, _leftTop.Y + _rowHeight * 3), false, true);
            DrawCampMark(g, new Point(_leftTop.X + _colWidth * 2, _leftTop.Y + _rowHeight * 3), true, true);
            DrawCampMark(g, new Point(_leftTop.X + _colWidth * 4, _leftTop.Y + _rowHeight * 3), true, true);
            DrawCampMark(g, new Point(_leftTop.X + _colWidth * 6, _leftTop.Y + _rowHeight * 3), true, true);
            DrawCampMark(g, new Point(_leftTop.X + _colWidth * 8, _leftTop.Y + _rowHeight * 3), true, false);
            //绘制棋盘第7行的兵营营地标志
            DrawCampMark(g, new Point(_leftTop.X + _colWidth * 0, _leftTop.Y + _rowHeight * 6), false, true);
            DrawCampMark(g, new Point(_leftTop.X + _colWidth * 2, _leftTop.Y + _rowHeight * 6), true, true);
            DrawCampMark(g, new Point(_leftTop.X + _colWidth * 4, _leftTop.Y + _rowHeight * 6), true, true);
            DrawCampMark(g, new Point(_leftTop.X + _colWidth * 6, _leftTop.Y + _rowHeight * 6), true, true);
            DrawCampMark(g, new Point(_leftTop.X + _colWidth * 8, _leftTop.Y + _rowHeight * 6), true, false);
            //绘制棋盘第8行的炮营营地标志
            DrawCampMark(g, new Point(_leftTop.X + _colWidth * 1, _leftTop.Y + _rowHeight * 7), true, true);
            DrawCampMark(g, new Point(_leftTop.X + _colWidth * 7, _leftTop.Y + _rowHeight * 7), true, true);
            //绘制拾子位置的标记
            DrawPickDropMark(g, _pickRow, _pickCol);
            //绘制落子位置的标记
            DrawPickDropMark(g, _dropRow, _dropCol);
        }
        //自定义类方法：绘制（炮和兵的）营地标志
        public void DrawCampMark(Graphics g, Point center, Boolean drawLeft, Boolean drawRight)
        {
            //偏移量和线段长度
            int offset = (int)(_rowHeight * 0.08),
                length = (int)(_rowHeight * 0.16);
            //直角点坐标
            Point corner = new Point();
            //画笔对象
            Pen thinPen = new Pen(Color.Black, 1);
            //是否需要绘制左边标志
            if (drawLeft == true)
            {
                //绘制左上角的直角边
                corner.X = center.X - offset;
                corner.Y = center.Y - offset;
                g.DrawLine(thinPen, new Point(corner.X, corner.Y),
                                    new Point(corner.X - length, corner.Y));
                g.DrawLine(thinPen, new Point(corner.X, corner.Y),
                                    new Point(corner.X, corner.Y - length));
                //绘制左下角的直角边
                corner.X = center.X - offset;
                corner.Y = center.Y + offset;
                g.DrawLine(thinPen, new Point(corner.X, corner.Y),
                                    new Point(corner.X - length, corner.Y));
                g.DrawLine(thinPen, new Point(corner.X, corner.Y),
                                    new Point(corner.X, corner.Y + length));
            }
            //是否需要绘制右边标志
            if (drawRight == true)
            {
                //绘制右上角的直角边
                corner.X = center.X + offset;
                corner.Y = center.Y - offset;
                g.DrawLine(thinPen, new Point(corner.X, corner.Y),
                                    new Point(corner.X + length, corner.Y));
                g.DrawLine(thinPen, new Point(corner.X, corner.Y),
                                    new Point(corner.X, corner.Y - length));
                //绘制右下角的直角边
                corner.X = center.X + offset;
                corner.Y = center.Y + offset;
                g.DrawLine(thinPen, new Point(corner.X, corner.Y),
                                    new Point(corner.X + length, corner.Y));
                g.DrawLine(thinPen, new Point(corner.X, corner.Y),
                                    new Point(corner.X, corner.Y + length));
            }
        }
        //自定义类方法：绘制棋子
        public void DrawPiece(Graphics g)
        {
            //逐行逐列绘制象棋棋子
            for (int row = 1; row <= 10; row++)
            {
                for (int col = 1; col <= 9; col++)
                {
                    //如果该位置存在棋子
                    if (_chess[row, col] != Piece.无子)
                    {
                        //在棋盘交点位置绘制棋子
                        g.DrawImage(_pieceBmp[(int)_chess[row,col]],
                                              new Point(_leftTop.X + (col - 1) * _colWidth - _pieceR,
                                                        _leftTop.Y + (row - 1) * _rowHeight - _pieceR));
                    }
                }
            }
            //在当前鼠标点位置绘制拾起的棋子，以显示出拾起的棋子随鼠标而动的效果
            if (_pickChess != Piece.无子)
            {
                g.DrawImage(_pieceBmp[(int)_pickChess], new Point(_curMousePoint.X - _pieceR, _curMousePoint.Y - _pieceR));
            }
        }
        //自定义类方法：把鼠标点击位置坐标转化为棋盘的行号和列号
        public bool ConvertPointToRowCol(Point p, out int row, out int col)
        {
            //获取与鼠标点击位置距离最近的棋盘交叉点的行号
            row = (p.Y - _leftTop.Y) / _rowHeight + 1;
            //如果鼠标点Y坐标超过棋盘行高的中线，则行号需要再加1
            if (((p.Y - _leftTop.Y) % _rowHeight) >= _rowHeight / 2)
            {
                row = row + 1;
            }
            //获取与鼠标点击位置距离最近的棋盘交叉点的列号
            col = (p.X - _leftTop.X) / _colWidth + 1;
            //如果鼠标点Y坐标超过棋盘行高的中线，则行号需要再加1
            if (((p.X - _leftTop.X) % _colWidth) >= _colWidth / 2)
            {
                col = col + 1;
            }

            //获取与鼠标点击位置距离最近的棋盘交叉点的坐标
            Point chessP = new Point();
            chessP.X = _leftTop.X + _colWidth * (col - 1);
            chessP.Y = _leftTop.Y + _rowHeight * (row - 1);
            //判断是否落子在棋盘半径之内，且在10行9列之内
            double dist = Math.Sqrt(Math.Pow(p.X - chessP.X, 2) + Math.Pow(p.Y - chessP.Y, 2));
            if ((dist <= _pieceR) && (row <= 10) && (row >= 1) && (col <= 9) && (col >= 1))
            {
                //返回true，表示该点击为有效点击
                return true;
            }
            else
            {
                //把行号和列号设置为0，并返回false，表示该点击为无效点击
                row = 0; col = 0;
                return false;
            }
        }
        //自定义类方法：绘制拾子或落子位置的标记
        public void DrawPickDropMark(Graphics g, int row, int col)
        {
            //如果拾子或落子位置不存在
            if (row != 0)
            {
                //画笔对象
                Pen pen = new Pen(Color.Yellow, 4);
                //拾子或落子位置的点坐标
                Point p = new Point(_leftTop.X + _colWidth * (col - 1), _leftTop.Y + _rowHeight * (row - 1));
                //在拾子或落子位置的四角绘制标记
                // 左上角标记
                g.DrawLine(pen, p.X - _pieceR, p.Y - _pieceR, p.X - _pieceR / 2, p.Y - _pieceR);
                g.DrawLine(pen, p.X - _pieceR, p.Y - _pieceR, p.X - _pieceR, p.Y - _pieceR / 2);

                // 右上角标记
                g.DrawLine(pen, p.X + _pieceR, p.Y - _pieceR, p.X + _pieceR / 2, p.Y - _pieceR);
                g.DrawLine(pen, p.X + _pieceR, p.Y - _pieceR, p.X + _pieceR, p.Y - _pieceR / 2);

                // 左下角标记
                g.DrawLine(pen, p.X - _pieceR, p.Y + _pieceR, p.X - _pieceR / 2, p.Y + _pieceR);
                g.DrawLine(pen, p.X - _pieceR, p.Y + _pieceR, p.X - _pieceR, p.Y + _pieceR / 2);

                // 右下角标记
                g.DrawLine(pen, p.X + _pieceR, p.Y + _pieceR, p.X + _pieceR / 2, p.Y + _pieceR);
                g.DrawLine(pen, p.X + _pieceR, p.Y + _pieceR, p.X + _pieceR, p.Y + _pieceR / 2);
            }
        }
        //构造方法
        public FormMain()
        {
            InitializeComponent();
            //根据屏幕的分辨率设置棋盘格子的行高和列度
            _rowHeight = Screen.PrimaryScreen.Bounds.Size.Height / 14;
            _colWidth = _rowHeight;
            //设置象棋棋盘左上角坐标
            _leftTop.X = 2 * _rowHeight;
            _leftTop.Y = _leftTop.Y;
            //把象棋棋盘的棋子数组初始化为“无子”
            for (int row = 1; row <= 10; row++)
            {
                for (int col = 1; col <= 9; col++)
                {
                    _chess[row, col] = Piece.无子;
                }
            }
            //装载红蓝双方所有的棋子位图文件（_bmpPiece[0]舍弃不用）
            for (int i = 1;i <= 14; i++)
            {
                _pieceBmp[i] = new Bitmap(((Piece)i).ToString() + ".bmp");
                _pieceBmp[i].MakeTransparent(Color.White);
            }
        }
        //Paint（窗口绘制）事件响应方法
        private void FormMain_Paint(object sender, PaintEventArgs e)
        {
            //绘制棋盘
            DrawBoard(e.Graphics);
            //绘制棋子
            DrawPiece(e.Graphics);
        }
        //“开局”菜单的Click事件响应方法
        private void MenuItemBegin_Click(object sender, EventArgs e)
        {
            //把象棋棋盘的棋子数组初始化为“无子”
            for (int row = 1; row <= 10; row++)
            {
                for (int col = 1; col <= 9; col++)
                {
                    _chess[row, col] = Piece.无子;
                }
            }
            //初始化蓝方棋子（蓝方在上）
            _chess[1, 1] = Piece.蓝车; _chess[1, 2] = Piece.蓝马; _chess[1, 3] = Piece.蓝象;
            _chess[1, 4] = Piece.蓝士; _chess[1, 5] = Piece.蓝将; _chess[1, 6] = Piece.蓝士;
            _chess[1, 7] = Piece.蓝象; _chess[1, 8] = Piece.蓝马; _chess[1, 9] = Piece.蓝车;
            _chess[3, 2] = Piece.蓝炮; _chess[3, 8] = Piece.蓝炮;
            _chess[4, 1] = Piece.蓝兵; _chess[4, 3] = Piece.蓝兵; _chess[4, 5] = Piece.蓝兵;
            _chess[4, 7] = Piece.蓝兵; _chess[4, 9] = Piece.蓝兵;
            //初始化蓝方棋子（红方在下）
            _chess[10, 1] = Piece.红车; _chess[10, 2] = Piece.红马; _chess[10, 3] = Piece.红相;
            _chess[10, 4] = Piece.红士; _chess[10, 5] = Piece.红帅; _chess[10, 6] = Piece.红士;
            _chess[10, 7] = Piece.红相; _chess[10, 8] = Piece.红马; _chess[10, 9] = Piece.红车;
            _chess[8, 2] = Piece.红炮; _chess[8, 8] = Piece.红炮;
            _chess[7, 1] = Piece.红卒; _chess[7, 3] = Piece.红卒; _chess[7, 5] = Piece.红卒;
            _chess[7, 7] = Piece.红卒; _chess[7, 9] = Piece.红卒;
            //初始化拾起的棋子值为“无子”
            _pickChess = Piece.无子;
            //初始化拾起棋子的行号和列号为0
            _pickRow = 0;
            _pickCol = 0;
            //初始化落下棋子的行号和列号为0
            _dropRow = 0;
            _dropCol = 0;
            //使窗口失效，并发送Paint消息，从而触发Paint事件响应方法重绘棋盘和棋子
            Invalidate();
        }

        private void FormMain_MouseDown(object sender, MouseEventArgs e)
        {
            //把鼠标点击位置坐标转换为棋盘的行号和列号
            int row, col;
            bool valid = ConvertPointToRowCol(new Point(e.X, e.Y), out row, out col);
            //判断鼠标点击是否有效
            if (valid == true)
            {
                //处理拾子动作（判断拾起的棋子值是否为“无子”，“无子”表示目前没有拾起棋子）
                if (_pickChess == Piece.无子)
                {
                    //判断该位置是否有棋子（只有当该位置存在棋子时，才能拾起棋子）
                    if (_chess[row, col] != Piece.无子)
                    {
                        //保存拾起的棋子值、行号、列号
                        _pickChess = _chess[row, col];
                        //保存拾子位置的行号和列号
                        _pickRow = row;
                        _pickCol = col;
                        //清空拾子位置的棋子值
                        _chess[_pickRow, _pickCol] = Piece.无子;
                        //强制刷新窗口（注意：Invalidate（）会触发窗口的Paint事件）
                        Invalidate();
                    }
                }
                //处理落子动作
                else
                {
                    //设置落子位置的棋子值为拾起的棋子值
                    _chess[row, col] = _pickChess;
                    //清空_pickChess值
                    _pickChess = Piece.无子;
                    //保存落子位置的行号和列号
                    _dropRow = row;
                    _dropCol = col;
                    //强制刷新窗口（注意：Invalidate（）会触发窗口的Paint事件）
                    Invalidate();
                }
            }
        }

        private void FormMain_MouseMove(object sender, MouseEventArgs e)
        {
            //保存当前鼠标所在点的坐标
            _curMousePoint = e.Location;
            //判断是否已经拾起棋子，以决定是否需要强制刷新
            if (_pickChess != Piece.无子)
            {
                //强制刷新窗口，以绘制出拾起的棋子随鼠标而动的效果
                Invalidate();
            }
        }
    }
}
