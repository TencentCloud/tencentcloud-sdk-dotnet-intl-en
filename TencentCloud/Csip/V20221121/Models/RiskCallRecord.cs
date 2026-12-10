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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class RiskCallRecord : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// API name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventName")]
        public string EventName{ get; set; }

        /// <summary>
        /// Chinese description of the api
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventDescCN")]
        public string EventDescCN{ get; set; }

        /// <summary>
        /// Interface description
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventDescEN")]
        public string EventDescEN{ get; set; }

        /// <summary>
        /// Product name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductName")]
        public string ProductName{ get; set; }

        /// <summary>
        /// Product Chinese Name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductNameCN")]
        public string ProductNameCN{ get; set; }

        /// <summary>
        /// Number of calls.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CallCount")]
        public long? CallCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EventName", this.EventName);
            this.SetParamSimple(map, prefix + "EventDescCN", this.EventDescCN);
            this.SetParamSimple(map, prefix + "EventDescEN", this.EventDescEN);
            this.SetParamSimple(map, prefix + "ProductName", this.ProductName);
            this.SetParamSimple(map, prefix + "ProductNameCN", this.ProductNameCN);
            this.SetParamSimple(map, prefix + "CallCount", this.CallCount);
        }
    }
}

