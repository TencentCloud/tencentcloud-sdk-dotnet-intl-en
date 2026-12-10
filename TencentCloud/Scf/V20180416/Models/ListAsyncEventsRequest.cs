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

    public class ListAsyncEventsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Function name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FunctionName")]
        public string FunctionName{ get; set; }

        /// <summary>
        /// Namespace
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Namespace")]
        public string Namespace{ get; set; }

        /// <summary>
        /// Filter (function version)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Qualifier")]
        public string Qualifier{ get; set; }

        /// <summary>
        /// Filter (invocation type list)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InvokeType")]
        public string[] InvokeType{ get; set; }

        /// <summary>
        /// Filter (event status list)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string[] Status{ get; set; }

        /// <summary>
        /// Filter (left-closed-right-open range of execution start time)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTimeInterval")]
        public TimeInterval StartTimeInterval{ get; set; }

        /// <summary>
        /// Filter (left-closed-right-open range of execution end time)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTimeInterval")]
        public TimeInterval EndTimeInterval{ get; set; }

        /// <summary>
        /// Valid values: ASC, DESC. Default value: DESC
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Order")]
        public string Order{ get; set; }

        /// <summary>
        /// Valid values: StartTime, EndTime. Default value: StartTime
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Orderby")]
        public string Orderby{ get; set; }

        /// <summary>
        /// Data offset. Default value: 0
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// Number of results to be returned. Default value: 20. Maximum value: 100
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// Filter (event invocation request ID)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InvokeRequestId")]
        public string InvokeRequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FunctionName", this.FunctionName);
            this.SetParamSimple(map, prefix + "Namespace", this.Namespace);
            this.SetParamSimple(map, prefix + "Qualifier", this.Qualifier);
            this.SetParamArraySimple(map, prefix + "InvokeType.", this.InvokeType);
            this.SetParamArraySimple(map, prefix + "Status.", this.Status);
            this.SetParamObj(map, prefix + "StartTimeInterval.", this.StartTimeInterval);
            this.SetParamObj(map, prefix + "EndTimeInterval.", this.EndTimeInterval);
            this.SetParamSimple(map, prefix + "Order", this.Order);
            this.SetParamSimple(map, prefix + "Orderby", this.Orderby);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "InvokeRequestId", this.InvokeRequestId);
        }
    }
}

