using System;
using System.Collections.Generic;

namespace CourseCatalog.DbFirst.Api.Data.Generated;

public partial class Course
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int CreatedByUserId { get; set; }

    public virtual User CreatedByUser { get; set; } = null!;
}
