using System;
using System.Collections.Generic;
using System.Text;

namespace AlertChangeIP.Classes
{
    public sealed class ProcessesIPChange
    {        
        private IPChangedItem ipChange { get; init; }

        public ProcessesIPChange(IPChangedItem ipChange)
        {
            this.ipChange = ipChange;
        }

        public async Task DoProcessIPChangeAsync()
        {
            try
            {
                //TODO: Add code to process the IP change here. ...!!!...

                await Helper.ShowDialog_Message_Async($"IP change processed {ipChange.ToString()}.", "IP Change Detected");
            }
            catch (Exception ex)
            {
                await Task.Delay(500);                                                                                                  // Wait 500 milliseconds before re-enqueueing the item
                IPChangedQueue.instance.Enqueue(ipChange);                                                                              // Re-enqueue the item for later processing

                await Helper.ShowDialog_Message_Async($"IP change process ERROR! {ipChange.ToString()} \n\n {ex.Message}", "Process IP Change exception!");
            }
        }
    }
}
