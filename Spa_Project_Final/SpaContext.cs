using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spa_Project_Final
{
    class SpaContext:DbContext
    {
        public DbSet<singleAnnualpack> SingleAnnualPack { get; set; }
        public DbSet<CoupleAnnualpack> CoupleAnnualPack { get; set; }
        public DbSet<GroupAnnualpack> GroupAnnualPack { get; set; }

        public DbSet<Grocery> TbGrocery { get; set; }

        public DbSet<singleHalfYrpack> SingleHalfYrPack { get; set; }

        public DbSet<CoupleHalfYrpack> CoupleHalfYrPack { get; set; }

        public DbSet<GroupHalfYrpack> GroupHalfYrPack { get; set; }

        public DbSet<GroupMonthlypack> GroupMonthlyPack { get; set; }


        public DbSet<SingleMonthlypack> SingleMonthlyPack { get; set; }


        public DbSet<CoupleMonthlypack> CoupleMonthlyPack { get; set; }

        public DbSet<Food> Tb1Food { get; set; }

        public DbSet<MembersTable> Members { get; set; }

        public DbSet<TBNonMembers> NonMembers { get; set; }
        public DbSet<NonMemberServices> Non_mem_service { get; set; }
        public DbSet<tblProduct> Tb1Product { get; set; }
        public DbSet<tblSupplier> Tb1Supplier { get; set; }
    }
}
