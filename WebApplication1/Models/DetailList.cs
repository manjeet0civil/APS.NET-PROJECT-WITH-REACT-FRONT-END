using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace WebApplication1.Models;

public partial class DetailList
{
    [Key]
	[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
	[Column("s_no")]
	public int SNo { get; set; }

	public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? Email { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public int? Age { get; set; }

    public string? Gender { get; set; }

    public string? AboutYourself { get; set; }
}
