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

namespace TencentCloud.Makers.V20261113.Models
{
    using System.Collections.Generic;

    public class CloudFunctionProjectRequestCountData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Site region. Valid values: mainland and intl.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Site")]
        public string Site{ get; set; }

        /// <summary>
        /// <p>Query scope.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scope")]
        public CloudFunctionProjectRequestCountScope Scope{ get; set; }

        /// <summary>
        /// <p>Aligned query start UTC timestamp in milliseconds.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public long? StartTime{ get; set; }

        /// <summary>
        /// <p>Aligned query end UTC timestamp in milliseconds.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public long? EndTime{ get; set; }

        /// <summary>
        /// <p>List of projects sorted by request count in descending order, with a maximum of 1,000 entries.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Items")]
        public CloudFunctionProjectRequestCountItem[] Items{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Site", this.Site);
            this.SetParamObj(map, prefix + "Scope.", this.Scope);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamArrayObj(map, prefix + "Items.", this.Items);
        }
    }
}

