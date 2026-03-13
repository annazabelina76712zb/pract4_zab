using System.Drawing;
using GeometryShape;


namespace TestProjectGeometry
{
    public class UnitTest1
    {
        [Fact]
        public void Test1()
        {
            GeometryShape.Rectangle rec = new GeometryShape.Rectangle();
            rec.Width = -1;
            rec.Height = -1;
            var otv = rec.Width;
            var otv2 = rec.Height;
            Assert.Equal(0, otv);
            Assert.Equal(0, otv2);

        }
        [Fact]
        public void Rectabgle_Area_Validate()
        {
            GeometryShape.Rectangle rec = new GeometryShape.Rectangle();
            rec.Width = 5;
            rec.Height = 3;
            double otv = rec.Area();
            Assert.Equal(30, otv);

   
        }
        [Fact]
        public void Test3()
        {
            GeometryShape.Rectangle rec = new GeometryShape.Rectangle();
            rec.Width = 0;
            rec.Height = 5;
            Assert.Throws<ArgumentException>(() => rec.Area());

        }
        [Fact]
        public void Test4()
        {
            GeometryShape.Rectangle rec = new GeometryShape.Rectangle();
            rec.Width = 10;
            rec.Height = 20;
            double perimetr = rec.Perimeter();
            Assert.Equal(0.0,perimetr); 

        }
        [Fact]
        public void Test5()
        {
            GeometryShape.Rectangle rec = new GeometryShape.Rectangle();
            rec.Width = 7;
            rec.Height = 4;
            string ex = "Информация о прямоугольнике: \n Ширина: 7\n Высота: 4";
          string res = rec.ToString();
            Assert.Equal(ex, res);


        }
        [Fact]
        public void Test6()
        {
            GeometryShape.Triangle rec = new GeometryShape.Triangle();
            rec.SideA = 3;
            rec.SideB = 4;
            rec.SideC = 5;
       
            Assert.Equal(3, rec.SideA);
            Assert.Equal(4, rec.SideB);
            Assert.Equal(5, rec.SideC);


        }

        [Fact]
        public void Test7()
        {
            GeometryShape.Triangle rec = new GeometryShape.Triangle();
            rec.SideA = 3;
            rec.SideB = 4;
            rec.SideC = 5;
            double area = rec.Area();
            Assert.Equal(5, area);


        }
        [Fact]
        public void Test8()
        {
            GeometryShape.Triangle rec = new GeometryShape.Triangle();
            rec.SideA = 3;
            rec.SideB = 4;
            rec.SideC = 5;
            double area = rec.Perimeter();
            Assert.Equal(12, area);


        }


    }
}