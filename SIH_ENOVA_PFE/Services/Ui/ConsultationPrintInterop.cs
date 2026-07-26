using Microsoft.JSInterop;



namespace SIH_ENOVA_PFE.Services.Ui;



/// <summary>Interop impression consultation — <c>wwwroot/js/erp.js</c> (globals).</summary>

public sealed class ConsultationPrintInterop(IJSRuntime jsRuntime)

{

    public async ValueTask PrintPrescriptionAsync(CancellationToken cancellationToken = default)

    {

        await InvokePrintAsync("vcPrintPrescription", cancellationToken);

    }



    public async ValueTask PrintTransferSheetAsync(CancellationToken cancellationToken = default)

    {

        await InvokePrintAsync("vcPrintTransferSheet", cancellationToken);

    }



    private async ValueTask InvokePrintAsync(string functionName, CancellationToken cancellationToken)

    {

        try

        {

            await jsRuntime.InvokeVoidAsync(functionName, cancellationToken);

        }

        catch (JSDisconnectedException)

        {

        }

        catch (JSException ex)

        {

            Console.Error.WriteLine($"[SIH Print] JS interop {functionName}: {ex.Message}");

        }

        catch (TaskCanceledException) when (cancellationToken.IsCancellationRequested)

        {

        }

    }

}


