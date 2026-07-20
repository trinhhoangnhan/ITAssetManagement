using System;
using System.Data.SqlClient;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraSplashScreen;
using ITAssetManagement.UI.Helpers;

namespace ITAssetManagement.UI.Infrastructure
{
    /// <summary>
    /// Executes UI operations with a consistent wait overlay and centralized error feedback.
    /// </summary>
    internal static class UiOperationRunner
    {
        /// <summary>
        /// Runs a synchronous operation while temporarily blocking duplicate user interaction.
        /// </summary>
        /// <param name="owner">The control that owns the wait overlay.</param>
        /// <param name="operation">The operation to execute.</param>
        public static void Run(Control owner, Action operation)
        {
            if (owner == null)
            {
                throw new ArgumentNullException(nameof(owner));
            }

            if (operation == null)
            {
                throw new ArgumentNullException(nameof(operation));
            }

            IOverlaySplashScreenHandle overlayHandle = SplashScreenManager.ShowOverlayForm(owner);
            try
            {
                operation();
            }
            catch (SqlException exception)
            {
                UiHelper.ShowError(exception);
            }
            catch (WebException exception)
            {
                UiHelper.ShowError(exception);
            }
            catch (UnauthorizedAccessException exception)
            {
                UiHelper.ShowError(exception);
            }
            catch (IOException exception)
            {
                UiHelper.ShowError(exception);
            }
            catch (ArgumentException exception)
            {
                UiHelper.ShowError(exception);
            }
            catch (InvalidOperationException exception)
            {
                UiHelper.ShowError(exception);
            }
            finally
            {
                SplashScreenManager.CloseOverlayForm(overlayHandle);
            }
        }

        /// <summary>
        /// Runs an asynchronous operation while temporarily blocking duplicate user interaction.
        /// </summary>
        /// <param name="owner">The control that owns the wait overlay.</param>
        /// <param name="operation">The operation to execute.</param>
        public static async Task RunAsync(Control owner, Func<Task> operation)
        {
            if (owner == null)
            {
                throw new ArgumentNullException(nameof(owner));
            }

            if (operation == null)
            {
                throw new ArgumentNullException(nameof(operation));
            }

            IOverlaySplashScreenHandle overlayHandle = SplashScreenManager.ShowOverlayForm(owner);
            try
            {
                await operation().ConfigureAwait(true);
            }
            catch (SqlException exception)
            {
                UiHelper.ShowError(exception);
            }
            catch (WebException exception)
            {
                UiHelper.ShowError(exception);
            }
            catch (UnauthorizedAccessException exception)
            {
                UiHelper.ShowError(exception);
            }
            catch (IOException exception)
            {
                UiHelper.ShowError(exception);
            }
            catch (ArgumentException exception)
            {
                UiHelper.ShowError(exception);
            }
            catch (InvalidOperationException exception)
            {
                UiHelper.ShowError(exception);
            }
            finally
            {
                SplashScreenManager.CloseOverlayForm(overlayHandle);
            }
        }
    }
}
