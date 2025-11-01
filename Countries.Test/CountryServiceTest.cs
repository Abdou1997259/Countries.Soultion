using AutoFixture;
using AutoMapper;
using Countries.Core.Dtos;
using Countries.Core.HttpClients;
using Countries.Core.Repositories;
using Countries.Core.Services;
using Countries.Domain.Models;
using Countries.Services.Services;
using FluentAssertions;
using Moq;
using Xunit.Abstractions;

namespace Countries.Test
{
    public class CountryServiceTest
    {
        private readonly ITestOutputHelper _testOutputHelper;
        private readonly ICountryService _service;
        private readonly ICountryBlockedRepository _countryBlockedRepository;
        private readonly ICountryTemporalBlockedRepository _countryRemporalRepository;
        private readonly ICountryLogRepository _countryLogRepository;
        private readonly Mock<ICountryBlockedRepository> _countryBlockedRepositoryMock;
        private readonly Mock<ICountryTemporalBlockedRepository> _countryRemporalRepositoryMock;
        private readonly Mock<ICountryLogRepository> _countryLogRepositoryMock;
        private readonly Mock<IIpApiClient> _ipApiClientMock;
        private readonly IMapper _mapper;
        private readonly Mock<IMapper> _mapperMock;
        private readonly IIpApiClient _ipApiClient;
        private readonly Fixture _fixture;

        public CountryServiceTest(ITestOutputHelper testOutputHelper)
        {
            _testOutputHelper = testOutputHelper;
            _fixture = new Fixture();
            _countryBlockedRepositoryMock = new Mock<ICountryBlockedRepository>();
            _countryLogRepositoryMock = new Mock<ICountryLogRepository>();
            _countryRemporalRepositoryMock = new Mock<ICountryTemporalBlockedRepository>();
            _mapperMock = new Mock<IMapper>();
            _ipApiClientMock = new Mock<IIpApiClient>();
            _countryBlockedRepository = _countryBlockedRepositoryMock.Object;
            _countryLogRepository = _countryLogRepositoryMock.Object;
            _countryRemporalRepository = _countryRemporalRepositoryMock.Object;
            _mapper = _mapperMock.Object;
            _ipApiClient = _ipApiClientMock.Object;
            _service = new CountryService(_countryBlockedRepository,
                _ipApiClient,
                _countryLogRepository,
                _mapper,
                _countryRemporalRepository
                );

        }
        #region AddBlockedCountry 
        [Fact]
        public void AddBlockedCountry_WhenCountryCodeNotSupplied_ThrowArgumentNullException()
        {

            CountryAddRequestDto countryAddRequestDto = null;

            Func<Result<CountryResponseDto>> action = () =>
            {
                return _service.AddBlockedCountry(countryAddRequestDto);
            };
            action.Should().Throw<ArgumentNullException>();

        }
        [Fact]
        public void AddBlockedCountry_WhenCountryCodeEmpty_ReturnFailedResult()
        {
            var country = _fixture
                .Build<CountryAddRequestDto>()
                .With(c => c.CountryCode, string.Empty)
                .Create();
            var actualResult = _service.AddBlockedCountry(country);
            actualResult.Success.Should().BeFalse();

        }
        [Fact]
        public void AddBlockedCountry_WhenCountryIsExisted_ReturnFailedResult()
        {

            var countryResponseDto = _fixture
                .Build<CountryResponseDto>()
                .With(c => c.CountryCode, "US")
                .Create();
            var countryAddRequestDto = _fixture
                .Build<CountryAddRequestDto>()
                .With(x => x.CountryCode, "US")
                .With(x => x.CountryName, "USA")
                .With(x => x.IpAddress, "8.8.8.8")
                .Create();
            var country = _fixture
                .Build<Country>()
                .With(x => x.CountryCode, "US")
                .With(x => x.CountryName, "USA")
                .With(x => x.IpAddress, "8.8.8.8")
                .Create();

            _mapperMock
                .Setup(m => m.Map<Country>(countryAddRequestDto))
                .Returns(country);

            _mapperMock
                .Setup(m => m.Map<CountryAddRequestDto>(country))
                .Returns(countryAddRequestDto);
            _countryBlockedRepositoryMock.Setup(r => r.IsExisted(country.CountryCode))
                .Returns(true);
            _countryBlockedRepositoryMock.Setup(r => r.Add(country))
                .Returns(country);

            var result = _service.AddBlockedCountry(countryAddRequestDto);
            result.Success.Should().BeFalse();
            result.Message.Should().NotBeNull();

        }
        [Fact]
        public void AddBlockedCountry_WhenCountryCodeValid_ReturnSuccessResult()
        {

            var countryResponseDto = _fixture
                .Build<CountryResponseDto>()
                .With(c => c.CountryCode, "US")
                .With(c => c.CountryName, "USA")
                .Create();
            var countryAddRequestDto = _fixture
                .Build<CountryAddRequestDto>()
                .With(c => c.CountryName, "USA")
                .With(x => x.CountryCode, "US")
                .With(c => c.IpAddress, "8.8.8.8")
                .Create();
            var country = _fixture
                .Build<Country>()
                .With(c => c.CountryName, "USA")
                .With(x => x.CountryCode, "US")
                .Create();

            _mapperMock
                .Setup(m => m.Map<Country>(countryAddRequestDto))
                .Returns(country);

            _mapperMock
                .Setup(m => m.Map<CountryAddRequestDto>(country))
                .Returns(countryAddRequestDto);
            _countryBlockedRepositoryMock.Setup(r => r.IsExisted(country.CountryCode))
                .Returns(false);
            _countryBlockedRepositoryMock.Setup(r => r.Add(country))
                .Returns(country);

            var result = _service.AddBlockedCountry(countryAddRequestDto);
            result.Success.Should().BeTrue();

        }
        #endregion

        #region DeleteBlockedCountry
        [Fact]
        public void DeleteBlockedCountry_WhenCountryCodeNotSupplied_ThrowArgumentNullException()
        {
            CountryDeleteRequestDto countryDeleteRequestDto = null;
            Func<Result<CountryResponseDto>> action = () =>
            {
                return _service.DeleteBlockedCountry(countryDeleteRequestDto);
            };
            action.Should().Throw<ArgumentNullException>();
        }
        [Fact]
        public void DeleteBlockedCountry_WhenCountryCodeEmpty_ReturnFailedResult()
        {
            var country = _fixture
                .Build<CountryDeleteRequestDto>()
                .With(c => c.CountryCode, string.Empty)
                .Create();
            var actualResult = _service.DeleteBlockedCountry(country);
            actualResult.Success.Should().BeFalse();
        }
        [Fact]
        public void DeleteBlockedCountry_WhenCountryNotExisted_ReturnFailedResult()
        {
            var countryDeleteRequestDto = _fixture
                .Build<CountryDeleteRequestDto>()
                .With(x => x.CountryCode, "US")
                .Create();
            _countryBlockedRepositoryMock.Setup(r => r.IsExisted(countryDeleteRequestDto.CountryCode))
                .Returns(false);
            var result = _service.DeleteBlockedCountry(countryDeleteRequestDto);
            result.Success.Should().BeFalse();
            result.Message.Should().NotBeNull();
        }
        [Fact]
        public void DeleteBlockedCountry_WhenCountryCannotDeleted_ReturnSuccessResult()
        {
            var countryResponseDto = _fixture
              .Build<CountryResponseDto>()
              .With(c => c.CountryCode, "US")
              .With(c => c.CountryName, "USA")
              .Create();
            var countryDeleteRequestDto = _fixture
                .Build<CountryDeleteRequestDto>()
                .With(x => x.CountryCode, "US")
                .Create();
            var country = _fixture
                .Build<Country>()
                .With(c => c.CountryName, "USA")
                .With(x => x.CountryCode, "US")
                .Create();
            _mapperMock
                .Setup(m => m.Map<Country>(countryDeleteRequestDto))
                .Returns(country);
            _mapperMock
                .Setup(m => m.Map<CountryDeleteRequestDto>(country))
                .Returns(countryDeleteRequestDto);
            _countryBlockedRepositoryMock.Setup(r => r.Delete(country.CountryCode))
                .Returns(false);
            _countryBlockedRepositoryMock.Setup(r => r.GetByCode(countryDeleteRequestDto.CountryCode))
                .Returns(country);
            var result = _service.DeleteBlockedCountry(countryDeleteRequestDto);
            result.Success.Should().BeFalse();
        }

        [Fact]
        public void DeleteBlockedCountry_WhenCountryCodeValid_ReturnSuccessResult()
        {
            var countryResponseDto = _fixture
                .Build<CountryResponseDto>()
                .With(c => c.CountryCode, "US")
                .With(c => c.CountryName, "USA")
                .Create();
            var countryDeleteRequestDto = _fixture
                .Build<CountryDeleteRequestDto>()
                .With(x => x.CountryCode, "US")
                .Create();
            var country = _fixture
                .Build<Country>()
                .With(c => c.CountryName, "USA")
                .With(x => x.CountryCode, "US")
                .Create();
            _mapperMock
                .Setup(m => m.Map<Country>(countryDeleteRequestDto))
                .Returns(country);
            _mapperMock
                .Setup(m => m.Map<CountryDeleteRequestDto>(country))
                .Returns(countryDeleteRequestDto);

            _countryBlockedRepositoryMock.Setup(r => r.Delete(country.CountryCode))
                .Returns(true);
            _countryBlockedRepositoryMock.Setup(r => r.GetByCode(countryDeleteRequestDto.CountryCode))
                .Returns(country);
            var result = _service.DeleteBlockedCountry(countryDeleteRequestDto);
            result.Success.Should().BeTrue();
        }
        #endregion

        #region GetBlockedCountries
        [Fact]
        public void GetBlockedCountries_WhenDtoIsInvalid_ReturnsFailResult()
        {
            // Arrange
            var invalidDto = _fixture.Build<PaginatedCountryRequestDto>()
                                     .With(d => d.PageNumber, 0)  // invalid page number
                                     .Create();

            // Act
            var result = _service.GetBlockedCountries(invalidDto);

            // Assert
            result.Success.Should().BeFalse();
            result.Message.Should().NotBeNullOrWhiteSpace();
        }
        [Fact]
        public void GetBlockedCountries_WhenNoCountriesExist_ReturnsEmptyList()
        {
            // Arrange
            var dto = _fixture.Build<PaginatedCountryRequestDto>()
                              .With(d => d.PageNumber, 1)
                              .With(d => d.PageSize, 10)
                              .With(d => d.SearchingWord, string.Empty)
                              .Create();

            _countryBlockedRepositoryMock
                .Setup(r => r.GetSpecifications(
                    It.IsAny<Func<Country, CountryResponseDto>>(),
                    It.IsAny<Func<Country, bool>>(),
                    It.IsAny<int>(),
                    It.IsAny<int>()))
                .Returns(new List<CountryResponseDto>());
            _countryBlockedRepositoryMock
                .Setup(r => r.Count(It.IsAny<Func<Country, bool>>()))
                .Returns(0);

            // Act
            Result<PaginatedResponseDto<CountryResponseDto>> result = _service.GetBlockedCountries(dto);

            // Assert

            result.Success.Should().BeTrue();
            result.Data.Values.Should().BeEmpty();
            result.Data.TotalCount.Should().Be(0);
        }
        [Fact]
        public void GetBlockedCountries_WhenCountriesExist_ReturnsPaginatedResult()
        {
            // Arrange
            var dto = _fixture.Build<PaginatedCountryRequestDto>()
                              .With(d => d.PageNumber, 1)
                              .With(d => d.PageSize, 2)
                              .With(d => d.SearchingWord, string.Empty)
                              .Create();

            var countries = _fixture.Build<CountryResponseDto>()
                                    .CreateMany(2)
                                    .ToList();

            _countryBlockedRepositoryMock
                .Setup(r => r.GetSpecifications(
                    It.IsAny<Func<Country, CountryResponseDto>>(),
                    It.IsAny<Func<Country, bool>>(),
                    0, 2))
                .Returns(countries);

            _countryBlockedRepositoryMock
                .Setup(r => r.Count(It.IsAny<Func<Country, bool>>()))
                .Returns(2);

            // Act
            var result = _service.GetBlockedCountries(dto);

            // Assert
            result.Success.Should().BeTrue();
            result.Data.Values.Should().HaveCount(2);
            result.Data.TotalCount.Should().Be(2);
        }

        [Fact]
        public void GetBlockedCountries_WhenDtoIsNull_ThrowsArgumentNullException()
        {
            // Arrange
            PaginatedCountryRequestDto dto = null;

            // Act
            Action act = () => _service.GetBlockedCountries(dto);

            // Assert
            act.Should().Throw<ArgumentNullException>();
        }



        #endregion

        #region AddTemporalBlockedCountry

        [Fact]
        public void AddTemporalBlockedCountry_WhenDtoIsNull_ReturnsFailResult()
        {
            // Arrange
            TemporalBlockCountryAddRequestDto dto = null;

            // Act

            Func<Result<CountryResponseDto>> action = () =>
            {

                return _service.AddTemporalBlockedCountry(dto);
            };
            action.Should().Throw<ArgumentNullException>();
            // Assert


        }
        [Fact]
        public void AddTemporalBlockedCountry_WhenCountryAlreadyBlocked_ReturnsFail()
        {
            // Arrange
            var dto = _fixture.Build<TemporalBlockCountryAddRequestDto>()
                              .With(x => x.CountryCode, "US")
                              .With(x => x.CountryName, "USA")
                              .With(x => x.IpAddress, "8.8.8.8")
                              .With(x => x.DurationInMinutes, 60)
                              .Create();

            _countryRemporalRepositoryMock
                .Setup(r => r.IsExisted("US"))
                .Returns(true);

            // Act
            var result = _service.AddTemporalBlockedCountry(dto);

            // Assert
            result.Success.Should().BeFalse();
            result.Message.Should().Be("Temporal Country is already blocked");
        }

        [Fact]
        public void AddTemporalBlockedCountry_WhenValid_ReturnsSuccess()
        {
            // Arrange
            var dto = _fixture.Build<TemporalBlockCountryAddRequestDto>()
                              .With(x => x.CountryCode, "US")
                              .With(x => x.DurationInMinutes, 120)
                              .With(x => x.CountryName, "USA")
                              .With(x => x.IpAddress, "8.8.8.8")
                              .Create();

            var temporalCountry = _fixture.Build<TemporalCountry>()
                                          .With(x => x.CountryCode, "US")
                                          .Create();

            var responseDto = _fixture.Build<CountryResponseDto>()
                                      .With(x => x.CountryCode, "US")
                                      .Create();

            _countryRemporalRepositoryMock
                .Setup(r => r.IsExisted(dto.CountryCode))
                .Returns(false);

            _mapperMock
                .Setup(m => m.Map<TemporalCountry>(dto))
                .Returns(temporalCountry);

            _mapperMock
                .Setup(m => m.Map<CountryResponseDto>(temporalCountry))
                .Returns(responseDto);

            // Act
            var result = _service.AddTemporalBlockedCountry(dto);

            // Assert
            result.Success.Should().BeTrue();
            result.Message.Should().Be("Temporal country blocked successfully");
            result.Data.Should().NotBeNull();
            result.Data.CountryCode.Should().Be("US");

            _countryRemporalRepositoryMock.Verify(r => r.Add(It.IsAny<TemporalCountry>()), Times.Once);
        }

        #endregion

        #region VerifyIfIpBlocked


        [Fact]
        public async Task VerifyIfIpBlocked_ShouldReturnFail_WhenValidationFails()
        {
            // Arrange
            var invalidDto = new IpAddressVerfiyCodeRequestDto(); // Missing required fields

            // Act
            var result = await _service.VerifyIfIpBlocked(invalidDto);

            // Assert
            result.Success.Should().BeFalse();
            result.Message.Should().NotBeEmpty();
        }

        [Fact]
        public async Task VerifyIfIpBlocked_ShouldReturnFail_WhenNoCountryFound()
        {
            // Arrange
            var dto = new IpAddressVerfiyCodeRequestDto
            {

                IpAddress = "8.8.8.8",
                UserAgent = "TestAgent"
            };

            // Mock IP API response (if used internally)
            _ipApiClientMock
                .Setup(x => x.GetDetailsOfCountryByIp(dto.IpAddress))
                .ReturnsAsync(new Result<CountryResponseDto>()); // dummy response

            // Mock GetCountryByIpAddress to return no data (simulate "No Country with this IP")


            // Act
            var result = await _service.VerifyIfIpBlocked(dto);

            // Assert
            result.Success.Should().BeFalse();
            result.Message.Should().Be("No Country with this IP");
        }

        [Fact]
        public async Task VerifyIfIpBlocked_ShouldReturnOk_WhenCountryIsFound()
        {
            // Arrange
            var dto = new IpAddressVerfiyCodeRequestDto
            {
                IpAddress = "1.1.1.1",
                UserAgent = "Chrome"
            };

            var countryResponse = new CountryResponseDto
            {
                CountryCode = "US"
            };

            // Mock API
            _ipApiClientMock
                .Setup(x => x.GetDetailsOfCountryByIp(dto.IpAddress))
                .ReturnsAsync(new Result<CountryResponseDto>
                {
                    Data = countryResponse,
                    Success = true
                });

            // Mock GetCountryByIpAddress to return a valid result




            // Mock repository
            _countryBlockedRepositoryMock.Setup(x => x.IsExisted("US")).Returns(true);

            // Mock mapper
            _mapperMock
                .Setup(x => x.Map<CountryLogResponse>(It.IsAny<CountryLog>()))
                .Returns(new CountryLogResponse { CountryCode = "US", IsBlocked = true });

            // Act
            var result = await _service.VerifyIfIpBlocked(dto);

            // Assert
            result.Success.Should().BeTrue();
            result.Data.Should().NotBeNull();
            result.Data!.CountryCode.Should().Be("US");
            result.Data.IsBlocked.Should().BeTrue();

            _countryLogRepositoryMock.Verify(x => x.Add(It.IsAny<CountryLog>()), Times.Once);
        }
        #endregion
    }
}
