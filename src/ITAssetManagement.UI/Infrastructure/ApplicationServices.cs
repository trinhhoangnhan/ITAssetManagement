using System;
using ITAssetManagement.BUS;
using ITAssetManagement.DAO;

namespace ITAssetManagement.UI.Infrastructure
{
    /// <summary>
    /// Owns the application dependency graph and acts as the WinForms composition root.
    /// </summary>
    public sealed class ApplicationServices
    {
        private static ApplicationServices _current;

        private ApplicationServices(
            ConnectionBus connectionBus,
            MasterDataBus masterDataBus,
            ExtraMasterBus extraMasterBus,
            ThietBiBus thietBiBus,
            PhieuThietBiBus phieuThietBiBus,
            OperationalBus operationalBus,
            FtpBus ftpBus,
            AttachmentBus attachmentBus,
            CatalogTransferBus catalogTransferBus,
            ReportBus reportBus)
        {
            ConnectionBus = connectionBus ?? throw new ArgumentNullException(nameof(connectionBus));
            MasterDataBus = masterDataBus ?? throw new ArgumentNullException(nameof(masterDataBus));
            ExtraMasterBus = extraMasterBus ?? throw new ArgumentNullException(nameof(extraMasterBus));
            ThietBiBus = thietBiBus ?? throw new ArgumentNullException(nameof(thietBiBus));
            PhieuThietBiBus = phieuThietBiBus ?? throw new ArgumentNullException(nameof(phieuThietBiBus));
            OperationalBus = operationalBus ?? throw new ArgumentNullException(nameof(operationalBus));
            FtpBus = ftpBus ?? throw new ArgumentNullException(nameof(ftpBus));
            AttachmentBus = attachmentBus ?? throw new ArgumentNullException(nameof(attachmentBus));
            CatalogTransferBus = catalogTransferBus ?? throw new ArgumentNullException(nameof(catalogTransferBus));
            ReportBus = reportBus ?? throw new ArgumentNullException(nameof(reportBus));
        }

        /// <summary>
        /// Gets the current service container. The lazy fallback keeps WinForms Designer construction safe.
        /// </summary>
        public static ApplicationServices Current => _current ??= CreateDefault();

        /// <summary>
        /// Gets the database connection service.
        /// </summary>
        public ConnectionBus ConnectionBus { get; }

        /// <summary>
        /// Gets the master-data service.
        /// </summary>
        public MasterDataBus MasterDataBus { get; }

        /// <summary>
        /// Gets the extended master-data service.
        /// </summary>
        public ExtraMasterBus ExtraMasterBus { get; }

        /// <summary>
        /// Gets the device service.
        /// </summary>
        public ThietBiBus ThietBiBus { get; }

        /// <summary>
        /// Gets the allocation and return voucher service.
        /// </summary>
        public PhieuThietBiBus PhieuThietBiBus { get; }

        /// <summary>
        /// Gets the operational workflow service.
        /// </summary>
        public OperationalBus OperationalBus { get; }

        /// <summary>
        /// Gets the FTP configuration service.
        /// </summary>
        public FtpBus FtpBus { get; }

        /// <summary>
        /// Gets the attachment service.
        /// </summary>
        public AttachmentBus AttachmentBus { get; }

        /// <summary>
        /// Gets the catalog import/export service.
        /// </summary>
        public CatalogTransferBus CatalogTransferBus { get; }

        /// <summary>
        /// Gets the report and dashboard service.
        /// </summary>
        public ReportBus ReportBus { get; }

        /// <summary>
        /// Creates the production dependency graph.
        /// </summary>
        /// <returns>A fully initialized application service container.</returns>
        public static ApplicationServices CreateDefault()
        {
            DbProvider dbProvider = new DbProvider();

            ConnectionConfigDao connectionConfigDao = new ConnectionConfigDao();
            MasterDataDao masterDataDao = new MasterDataDao(dbProvider);
            ExtraMasterDao extraMasterDao = new ExtraMasterDao(dbProvider);
            ThietBiDao thietBiDao = new ThietBiDao(dbProvider);
            PhieuThietBiDao phieuThietBiDao = new PhieuThietBiDao(dbProvider);
            OperationalDao operationalDao = new OperationalDao(dbProvider);
            FtpConfigurationDao ftpConfigurationDao = new FtpConfigurationDao();
            FtpStorageDao ftpStorageDao = new FtpStorageDao();
            AttachmentDao attachmentDao = new AttachmentDao(dbProvider);
            CatalogTransferDao catalogTransferDao = new CatalogTransferDao(dbProvider);
            ReportDao reportDao = new ReportDao(dbProvider);

            ConnectionBus connectionBus = new ConnectionBus(connectionConfigDao);
            MasterDataBus masterDataBus = new MasterDataBus(masterDataDao);
            ExtraMasterBus extraMasterBus = new ExtraMasterBus(extraMasterDao);
            ThietBiBus thietBiBus = new ThietBiBus(thietBiDao);
            PhieuThietBiBus phieuThietBiBus = new PhieuThietBiBus(phieuThietBiDao);
            OperationalBus operationalBus = new OperationalBus(operationalDao);
            FtpBus ftpBus = new FtpBus(ftpConfigurationDao, ftpStorageDao);
            AttachmentBus attachmentBus = new AttachmentBus(
                attachmentDao,
                ftpConfigurationDao,
                ftpStorageDao);
            CatalogTransferBus catalogTransferBus = new CatalogTransferBus(
                catalogTransferDao,
                masterDataBus,
                extraMasterBus);
            ReportBus reportBus = new ReportBus(reportDao);

            return new ApplicationServices(
                connectionBus,
                masterDataBus,
                extraMasterBus,
                thietBiBus,
                phieuThietBiBus,
                operationalBus,
                ftpBus,
                attachmentBus,
                catalogTransferBus,
                reportBus);
        }

        /// <summary>
        /// Sets the application-wide service container.
        /// </summary>
        /// <param name="services">The initialized container.</param>
        public static void Initialize(ApplicationServices services)
        {
            _current = services ?? throw new ArgumentNullException(nameof(services));
        }
    }
}
