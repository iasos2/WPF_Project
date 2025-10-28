using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPF_Project
{
    public class Person
    {
        
        public required string Name { get; set; } // 이름
        public required string Address { get; set; } // 주소
        public required string Phone { get; set; } // 전화번호

        // required = 필수 한정자
        // 필수 한정자를 통해 객체 생성시 반드시 넣어야 할 값을 강제할 수 있음
       
    }
}
