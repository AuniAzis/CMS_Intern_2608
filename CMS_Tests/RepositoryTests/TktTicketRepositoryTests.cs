using CMS_Business.Mapper;
using DocumentFormat.OpenXml.InkML;
using NuGet.Protocol.Core.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
//Test Structure Reference: https://haacked.com/archive/2012/01/02/structuring-unit-tests.aspx/

namespace CMS_UnitTests.RepositoryTests
{
    public class TktTicketRepositoryTests
    {
        public class TktTicketRepositoryTestBase //Arrange: Common Setups
        {
            protected readonly TktTicketRepository _tktTicketRepository;
            protected readonly PublicHolidayRepository _publicHolidayRepository;
            protected readonly TktTicketUpdateRepository _tktTicketUpdateRepository;
            protected readonly Mock<IMapper> _mapperMock;
            protected readonly DbContextFactoryMock _dbContextFactoryMock;

            public TktTicketRepositoryTestBase(string databaseName) //isolated mockDb
            {
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseInMemoryDatabase(databaseName)
                    .Options;

                _dbContextFactoryMock = new DbContextFactoryMock(options);
                _mapperMock = new Mock<IMapper>();
                _tktTicketRepository = new TktTicketRepository(_dbContextFactoryMock, _mapperMock.Object, _publicHolidayRepository, _tktTicketUpdateRepository);
            }

            protected void AddTicketToContext(ApplicationDbContext context, int id, string title, string description,
                                                            bool isClosed = false, DateTime createdDate = default(DateTime),
                                                            Guid userId = default(Guid))
            {
                context.TktTickets.Add(new TktTicket
                {
                    Id = id,
                    Title = title,
                    Description = description,
                    IsClosed = isClosed,
                    CreatedDate = createdDate,
                    RaisedByUserId = userId,
                    AssignedToUserId = userId,

                    // Other required properties/ arguments required by method
                });
                context.SaveChanges();
            }

            public class DbContextFactoryMock : IDbContextFactory<ApplicationDbContext>
            {
                private readonly DbContextOptions<ApplicationDbContext> _options;

                public DbContextFactoryMock(DbContextOptions<ApplicationDbContext> options)
                {
                    _options = options;
                }

                public ApplicationDbContext CreateDbContext()
                {
                    return new ApplicationDbContext(_options);
                }
            }
        }

        public class TktTicket_Create : TktTicketRepositoryTestBase
        {
            public TktTicket_Create() : base("TestDbForCreate")
            {
            }

            [Fact]
            public async Task Create_ShouldAddTicketAndReturnDto()
            {
                var expectedTicketDto = new TktTicketDTO
                {
                    Title = "Test Ticket Title",
                    Description = "Test Ticket Description",
                };

                var ticket = new TktTicket { /* set properties */ };
                _mapperMock.Setup(m => m.Map<TktTicketDTO, TktTicket>(It.IsAny<TktTicketDTO>()))
                    .Returns((TktTicketDTO source) => new TktTicket
                    {
                        Title = source.Title,
                        Description = source.Description,
                        // Other required properties 
                    });

                _mapperMock.Setup(m => m.Map<TktTicket, TktTicketDTO>(It.IsAny<TktTicket>())).Returns(expectedTicketDto);

                // Act
                var result = await _tktTicketRepository.Create(expectedTicketDto);

                // Assert
                using (new AssertionScope())
                {
                    // (1) actual/ return value (result) 
                    result.Should().NotBeNull();
                    result.Should().BeOfType<TktTicketDTO>();

                    //(2) database state should contain new ticket
                    using var assertContext = _dbContextFactoryMock.CreateDbContext();
                    assertContext.TktTickets.Should().ContainSingle(); // Asserting the ticket was added
                }
            }

            [Fact]
            public async Task Create_WithNullDto_ShouldThrowArgumentException()
            {
                // Act
                Func<Task> act = async () => await _tktTicketRepository.Create(null);

                // Assert 
                await act.Should().ThrowAsync<ArgumentNullException>();
            }
        }

        public class TktTicket_Update : TktTicketRepositoryTestBase
        {
            public TktTicket_Update() : base("TestDbForUpdate")
            {
            }

            [Fact]
            public async Task Update_ExistingTicket_ShouldUpdateAndReturnDto()
            {
                // Arrange
                var ticketId = 1;
                AddTicketToContext(_dbContextFactoryMock.CreateDbContext(), ticketId, "Original Title", "Original Description");

                var updateDto = new TktTicketDTO
                {
                    Id = ticketId,
                    Title = "Updated Title",
                    Description = "Updated Description"
                    // ... other updated properties ...
                };

                _mapperMock.Setup(m => m.Map<TktTicket, TktTicketDTO>(It.IsAny<TktTicket>())).Returns(updateDto); //setup + create updateDto for use later

                // Act
                var result = await _tktTicketRepository.Update(updateDto); //pass updateDto to Update method, then return "result"

                // Assert
                using (new AssertionScope())
                {
                    // (1) input vs Update method's return value (output)
                    result.Should().BeEquivalentTo(updateDto);

                    // (2) input vs database's actual state, ensuring the data is reflected in the database
                    using var assertContext = _dbContextFactoryMock.CreateDbContext();
                    var updatedTicket = await assertContext.TktTickets.FindAsync(ticketId);
                    updatedTicket.Title.Should().Be(updateDto.Title);
                    updatedTicket.Description.Should().Be(updateDto.Description);
                }
            }

            [Fact]
            public async Task Update_NonExistingTicket_ShouldReturnOriginalDto()
            {
                // Arrange
                var nonExistingUpdateDto = new TktTicketDTO
                {
                    Id = 99, // Non-existing ID
                    Title = "Non-Existing Title",
                    // ... other properties ...
                };

                // Act
                var result = await _tktTicketRepository.Update(nonExistingUpdateDto);

                // Assert
                result.Should().BeEquivalentTo(nonExistingUpdateDto);
            }

            [Fact]
            public async Task Update_NullDto_ShouldThrowArgumentNullException()
            {
                // Act
                Func<Task> act = async () => await _tktTicketRepository.Update(null);

                // Assert
                await act.Should().ThrowAsync<ArgumentNullException>();
            }
        }


        public class TktTicket_GetById : TktTicketRepositoryTestBase
        {
            public TktTicket_GetById() : base("TestDbForGetById")
            {
            }

            [Fact]
            public async Task GetById_ExistingTicketId_ShouldReturnTicketDto()
            {
                // Arrange specific to this test
                var expectedDto = new TktTicketDTO { /* Expected data */ };
                _mapperMock.Setup(m => m.Map<TktTicket, TktTicketDTO>(It.IsAny<TktTicket>())).Returns(expectedDto);

                using (var context = _dbContextFactoryMock.CreateDbContext())
                {
                    AddTicketToContext(context, 1, "Test Ticket Title", "Test Ticket Description");
                }

                // Act
                var result = await _tktTicketRepository.GetById(1);

                // Assert
                result.Should().BeEquivalentTo(expectedDto);
            }

            [Fact]
            public async Task GetById_NonExistingTicketId_ShouldReturnEmptyDto()
            {
                // Act
                var result = await _tktTicketRepository.GetById(99); // Id that does not exist

                // Assert
                result.Should().BeEquivalentTo(new TktTicketDTO(), options => options
                    .Excluding(dto => dto.CreatedDate)
                    .Excluding(dto => dto.UpdatedDate));
            }

            // Other tests related to Get can be added here
        }

        //public class TktTicket_GetAllActive : TktTicketRepositoryTestBase
        //{
        //    public TktTicket_GetAllActive() : base("TestDbForGetAllActive")
        //    {
        //    }

        //    [Fact]
        //    public async Task GetAllActive_ShouldReturnActiveTktDto()
        //    {
        //        //Arrange
        //        var expectedDto = new TktTicketDTO { Id = 1, Title = "Test Ticket Title", Description = "Test Ticket Description", IsClosed = false };
        //        _mapperMock.Setup(m => m.Map<TktTicket, TktTicketDTO>(It.IsAny<TktTicket>())).Returns(expectedDto);

        //        using (var context = _dbContextFactoryMock.CreateDbContext())
        //        {
        //            AddTicketToContext(context, 1, "Test Ticket Title", "Test Ticket Description", false);
        //        }

        //        var result = await _repository.GetAllActive();


        //        result.Should().BeEquivalentTo(expectedDto);



        //        // Debug: Check the number of tickets in the context after adding

        //    }

        //    [Fact]
        //    public async Task GetAllActive_ShouldReturnActiveTktDto()
        //    {
        //        //Arrange
        //        var expectedDto = new TktTicketDTO { };
        //        //_mapperMock.Setup(m => m.Map<TktTicket, TktTicketDTO>(It.IsAny<TktTicket>())).Returns(expectedDto);

        //        using var context = _dbContextFactoryMock.CreateDbContext();
        //        AddTicketToContext(context, 1, "Test Title 1", "Test Description 1", false);
        //        AddTicketToContext(context, 2, "Test Title 2", "Test Description 2", false);
        //        AddTicketToContext(context, 3, "Test Title 3", "Test Description 3", true);

        //        _mapperMock.Setup(m => m.Map<TktTicket, TktTicketDTO>(It.IsAny<TktTicket>()))
        //        .Returns((TktTicket source) => new TktTicketDTO
        //        {
        //            // Map relevant properties from source to DTO
        //            Id = source.Id,
        //            Title = source.Title,
        //            Description = source.Description,
        //            IsClosed = source.IsClosed
        //            // Other properties as needed
        //        });






        //        // Debug: Check the number of tickets in the context after adding
        //        var addedTicketCount = context.TktTickets.Count();
        //        Assert.Equal(3, addedTicketCount); // Ensure 3 tickets are in the context

        //        // Act


        //        var ticketsInDb = context.TktTickets.ToList();
        //        Assert.Equal(3, ticketsInDb.Count);  // Make sure tickets are actually in the database

        //        var result = await _repository.GetAllActive();
        //        //Assert
        //        result.Should().HaveCount(2)
        //            .And.OnlyContain(ticket => !ticket.IsClosed);

        //    }

        //}

        public class TktTicket_GetAllActive_or_Closed : TktTicketRepositoryTestBase
        {
            public TktTicket_GetAllActive_or_Closed() : base("TestDbForGetAllActive_or_Closed")
            {
            }

            [Fact]
            public async Task GetAllActive_Or_Closed_ShouldReturnActiveOrClosedTktDto()
            {
                // Arrange - Local AutoMapper setup (not sure why mockmapper doesn't work)
                var localMapperConfig = new MapperConfiguration(cfg =>
                {
                    cfg.AddProfile(new MappingProfile()); 
                });
                var localMapper = localMapperConfig.CreateMapper();

                // Arrange - DbContext setup as usual
                using var context = _dbContextFactoryMock.CreateDbContext();
                AddTicketToContext(context, 1, "Test Title 1", "Test Description 1", false, DateTime.Now);
                AddTicketToContext(context, 2, "Test Title 2", "Test Description 2", false, DateTime.Now);
                AddTicketToContext(context, 3, "Test Title 3", "Test Description 3", true, DateTime.Now);
                AddTicketToContext(context, 4, "Test Title 4", "Test Description 4", true, DateTime.Now);
                AddTicketToContext(context, 5, "Test Title 5", "Test Description 5", true, DateTime.Now);

                // Create repository instance using the local mapper
                TktTicketRepository repository = new TktTicketRepository(_dbContextFactoryMock, localMapper, _publicHolidayRepository, _tktTicketUpdateRepository);

                // Act
                var resultActive = await repository.GetAll_Active(); //Test for GetAllActive()
                var resultClosed = await repository.GetAll_Closed(); //Test for GetAllClosed()

                // Assert
                using (new AssertionScope())
                {
                    resultActive.Should().HaveCount(2)
                              .And.OnlyContain(ticket => !ticket.IsClosed);

                    resultClosed.Should().HaveCount(3)
                            .And.OnlyContain(ticket => ticket.IsClosed);
                }

            }
        }
        
        public class TktTicket_GetAllActive_or_Closed_ById : TktTicketRepositoryTestBase
        {
            public TktTicket_GetAllActive_or_Closed_ById() : base("TestDbForGetAllActive_or_Closed_ById")
            {
            }

            [Fact]
            public async Task GetAllActive_Or_Closed_ById_ShouldReturnActiveOrClosedTktDto()
            {
                // Arrange - Local AutoMapper setup (not sure why mockmapper doesn't work)
                var localMapperConfig = new MapperConfiguration(cfg =>
                {
                    cfg.AddProfile(new MappingProfile()); 
                });
                var localMapper = localMapperConfig.CreateMapper();

                // Arrange
                var userId = Guid.NewGuid(); //declare 1 userId

                using var context = _dbContextFactoryMock.CreateDbContext();

                AddTicketToContext(context, 1, "Test Title 1", "Test Description 1", false, DateTime.Now, userId); //active & same userId
                AddTicketToContext(context, 2, "Test Title 2", "Test Description 2", false, DateTime.Now, userId); //active & same userId
                AddTicketToContext(context, 3, "Test Title 3", "Test Description 3", false, DateTime.Now, Guid.NewGuid()); // Different User
                AddTicketToContext(context, 4, "Test Title 4", "Test Description 4", true, DateTime.Now, userId); //closed & same userId
                AddTicketToContext(context, 5, "Test Title 5", "Test Description 5", true, DateTime.Now, Guid.NewGuid()); //Different user
                

                // Create repository instance using the local mapper
                TktTicketRepository repository = new TktTicketRepository(_dbContextFactoryMock, localMapper, _publicHolidayRepository, _tktTicketUpdateRepository);

                // Act
                var resultActive = await repository.GetAllAssignedOrRaisedbyUserId_Active(userId); 
                var resultClosed = await repository.GetAllAssignedOrRaisedbyUserId_Closed(userId); 

                // Assert
                using (new AssertionScope())
                {
                    resultActive.Should().HaveCount(2)
                              .And.OnlyContain(ticket => !ticket.IsClosed && (ticket.RaisedByUserId == userId || ticket.AssignedToUserId == userId));

                    resultClosed.Should().HaveCount(1)
                              .And.OnlyContain(ticket => ticket.IsClosed && (ticket.RaisedByUserId == userId || ticket.AssignedToUserId == userId));
                }

            }
        }

        

        public class AutoMapperConfigurationTests //to test mapper configuration
        {
            private readonly IMapper _mapperForCfgTest;

            public AutoMapperConfigurationTests()
            {
                var config = new MapperConfiguration(cfg =>
                {
                    // Add AutoMapper profile or mapping configurations here
                    cfg.AddProfile<MappingProfile>(); // Actual mapping profile
                });

                _mapperForCfgTest = config.CreateMapper();
            }

            [Fact]
            public void TktTicket_To_TktTicketDTO_Mapping_IsValid()
            {
                // Arrange
                var tktTicket = new TktTicket
                {
                    Title = "Test Ticket Title",
                    Description = "Test Ticket Description",
                };

                // Act
                var tktTicketDTO = _mapperForCfgTest.Map<TktTicketDTO>(tktTicket);

                // Assert
                using (new AssertionScope())
                {
                    tktTicketDTO.Should().NotBeNull();
                    tktTicket.Title.Should().BeEquivalentTo(tktTicketDTO.Title);
                }
            }
        }




    }
}
