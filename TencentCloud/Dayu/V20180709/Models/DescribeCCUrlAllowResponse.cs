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

namespace TencentCloud.Dayu.V20180709.Models
{
    using System.Collections.Generic;

    public class DescribeCCUrlAllowResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// This field has been replaced by `RecordList` and should not be used
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Data")]
        public KeyValue[] Data{ get; set; }

        /// <summary>
        /// Total number of records
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Total")]
        public ulong? Total{ get; set; }

        /// <summary>
        /// Returned Blocklist/allowlist record,
        /// If "Key":"url", "Value": URL;
        /// If "Key":"domain", "Value": domain name.
        /// If "Key":"type", "Value" can be `white` (allowlist) or `black` (blocklist).
        /// If "Key":"protocol", "Value": CC protection type (HTTP protection or HTTPS domain name protection);
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecordList")]
        public KeyValueRecord[] RecordList{ get; set; }

        /// <summary>
        /// The unique request ID, which is returned for each request. RequestId is required for locating a problem.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Data.", this.Data);
            this.SetParamSimple(map, prefix + "Total", this.Total);
            this.SetParamArrayObj(map, prefix + "RecordList.", this.RecordList);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

