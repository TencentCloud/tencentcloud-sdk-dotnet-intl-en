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

namespace TencentCloud.Tat.V20201028.Models
{
    using System.Collections.Generic;

    public class InvokerRecord : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Invoker ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InvokerId")]
        public string InvokerId{ get; set; }

        /// <summary>
        /// Execution time. format: YYYY-MM-DDThh:MM:ssZ.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InvokeTime")]
        public string InvokeTime{ get; set; }

        /// <summary>
        /// Execution reason.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Reason")]
        public string Reason{ get; set; }

        /// <summary>
        /// Command execution ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InvocationId")]
        public string InvocationId{ get; set; }

        /// <summary>
        /// Trigger result.
        /// 
        /// - PENDING: waiting for distribution.
        /// - RUNNING: command RUNNING.
        /// - CANCELLING: canceling.
        /// - SUCCESS: command success.
        /// - TIMEOUT: command timeout.
        /// - FAILED: command FAILED.
        /// - CANCELLED: all commands canceled.
        /// - PARTIAL_FAILED: the command partially failed.
        /// - PARTIAL_CANCELLED: the command is partially canceled.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Result")]
        public string Result{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InvokerId", this.InvokerId);
            this.SetParamSimple(map, prefix + "InvokeTime", this.InvokeTime);
            this.SetParamSimple(map, prefix + "Reason", this.Reason);
            this.SetParamSimple(map, prefix + "InvocationId", this.InvocationId);
            this.SetParamSimple(map, prefix + "Result", this.Result);
        }
    }
}

