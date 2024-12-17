using System;
using System.Collections.Generic;

namespace Dto_Common_Enteties;
public  class LendDto
{
    

    
     public short Id { get; set; }

     public short? UserId { get; set; }

     public short? CarId { get; set; }

     public DateOnly? Date { get; set; }

     public short? Hour { get; set; }

     public bool? Retuned { get; set; }

     public virtual CarDto? Car { get; set; }

     //public virtual ICollection<Return> Returns { get; set; } = new List<Return>();

     public virtual UserDto? User { get; set; }
 }
 



