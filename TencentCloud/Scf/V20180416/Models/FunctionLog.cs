/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Scf.V20180416.Models
{
    using System.Collections.Generic;

    public class FunctionLog : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Function name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FunctionName")]
        public string FunctionName{ get; set; }

        /// <summary>
        /// Returned value after function execution
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetMsg")]
        public string RetMsg{ get; set; }

        /// <summary>
        /// requestId for executing the function
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }

        /// <summary>
        /// Time point when the function starts execution
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// Function execution result. 0 indicates successful execution, 2 indicates the function is running, 3 indicates an execution interrupt, and other values indicate failure.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetCode")]
        public long? RetCode{ get; set; }

        /// <summary>
        /// Whether the function call ends. If so, 1 means execution ended, and additional values indicate a call exception.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InvokeFinished")]
        public long? InvokeFinished{ get; set; }

        /// <summary>
        /// Function execution duration in milliseconds.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Duration")]
        public float? Duration{ get; set; }

        /// <summary>
        /// Billing duration of a function. It is rounded up to the nearest 100 ms based on the duration, in ms.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillDuration")]
        public long? BillDuration{ get; set; }

        /// <summary>
        /// Memory size actually consumed during function execution, in bytes.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemUsage")]
        public long? MemUsage{ get; set; }

        /// <summary>
        /// Log output during function execution
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Log")]
        public string Log{ get; set; }

        /// <summary>
        /// Log level.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        [System.Obsolete]
        public string Level{ get; set; }

        /// <summary>
        /// Log source
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        [System.Obsolete]
        public string Source{ get; set; }

        /// <summary>
        /// Number of retries.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetryNum")]
        public ulong? RetryNum{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FunctionName", this.FunctionName);
            this.SetParamSimple(map, prefix + "RetMsg", this.RetMsg);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "RetCode", this.RetCode);
            this.SetParamSimple(map, prefix + "InvokeFinished", this.InvokeFinished);
            this.SetParamSimple(map, prefix + "Duration", this.Duration);
            this.SetParamSimple(map, prefix + "BillDuration", this.BillDuration);
            this.SetParamSimple(map, prefix + "MemUsage", this.MemUsage);
            this.SetParamSimple(map, prefix + "Log", this.Log);
            this.SetParamSimple(map, prefix + "Level", this.Level);
            this.SetParamSimple(map, prefix + "Source", this.Source);
            this.SetParamSimple(map, prefix + "RetryNum", this.RetryNum);
        }
    }
}

