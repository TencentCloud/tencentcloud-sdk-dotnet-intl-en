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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class UsageDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Invocation source</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CallSource")]
        public CallSource CallSource{ get; set; }

        /// <summary>
        /// <p>Measurement ID, used for reconciliation/tracing</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DosageId")]
        public string DosageId{ get; set; }

        /// <summary>
        /// <p>Call timestamp (Unix seconds).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventTime")]
        public string EventTime{ get; set; }

        /// <summary>
        /// <p>Exclusive to MODEL domain</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Model")]
        public ModelUsageDetail Model{ get; set; }

        /// <summary>
        /// <p>Exclusive to the PLUGIN domain</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Plugin")]
        public PluginUsageDetail Plugin{ get; set; }

        /// <summary>
        /// <p>Call chain tracing ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TraceId")]
        public string TraceId{ get; set; }

        /// <summary>
        /// <p>User ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserId")]
        public string UserId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "CallSource.", this.CallSource);
            this.SetParamSimple(map, prefix + "DosageId", this.DosageId);
            this.SetParamSimple(map, prefix + "EventTime", this.EventTime);
            this.SetParamObj(map, prefix + "Model.", this.Model);
            this.SetParamObj(map, prefix + "Plugin.", this.Plugin);
            this.SetParamSimple(map, prefix + "TraceId", this.TraceId);
            this.SetParamSimple(map, prefix + "UserId", this.UserId);
        }
    }
}

