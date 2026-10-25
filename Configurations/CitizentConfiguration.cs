using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using مشروع_للبلدية.Models;

namespace مشروع_للبلدية.Configurations
{
    public class CitizentConfiguration: IEntityTypeConfiguration<Citizent>
    {
        public void Configure(EntityTypeBuilder<Citizent> builder)
        {

            builder.HasData(new List<Citizent>() {








                });
        }
    }
}
