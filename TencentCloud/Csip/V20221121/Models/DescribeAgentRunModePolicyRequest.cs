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

    public class DescribeAgentRunModePolicyRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Member id of the organization account.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string[] MemberId{ get; set; }

        /// <summary>
        /// <p>Security-first offset. Default value: 0.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvanceOffset")]
        public long? AdvanceOffset{ get; set; }

        /// <summary>
        /// <p>Security-first page size. Default value: 20. Maximum value: 100.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvanceLimit")]
        public long? AdvanceLimit{ get; set; }

        /// <summary>
        /// <p>Fuzzy search by instance ID, instance name, private IP, or public IP of security-first machines.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvanceKeyword")]
        public string AdvanceKeyword{ get; set; }

        /// <summary>
        /// <p>Custom offset. Default value: 0.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomOffset")]
        public long? CustomOffset{ get; set; }

        /// <summary>
        /// <p>Custom page size. Default value: 20. Maximum value: 100.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomLimit")]
        public long? CustomLimit{ get; set; }

        /// <summary>
        /// <p>Fuzzy search by instance ID, instance name, private IP, or public IP of custom machines.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomKeyword")]
        public string CustomKeyword{ get; set; }

        /// <summary>
        /// <p>Business-first offset. Default value: 0.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BasicOffset")]
        public long? BasicOffset{ get; set; }

        /// <summary>
        /// <p>Business-first page size. Default value: 20. Maximum value: 100.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BasicLimit")]
        public long? BasicLimit{ get; set; }

        /// <summary>
        /// <p>Array of Filter conditions (Multiple filters are combined with AND; multiple Values within a Filter are combined with OR).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BasicFilters")]
        public Filters[] BasicFilters{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
            this.SetParamSimple(map, prefix + "AdvanceOffset", this.AdvanceOffset);
            this.SetParamSimple(map, prefix + "AdvanceLimit", this.AdvanceLimit);
            this.SetParamSimple(map, prefix + "AdvanceKeyword", this.AdvanceKeyword);
            this.SetParamSimple(map, prefix + "CustomOffset", this.CustomOffset);
            this.SetParamSimple(map, prefix + "CustomLimit", this.CustomLimit);
            this.SetParamSimple(map, prefix + "CustomKeyword", this.CustomKeyword);
            this.SetParamSimple(map, prefix + "BasicOffset", this.BasicOffset);
            this.SetParamSimple(map, prefix + "BasicLimit", this.BasicLimit);
            this.SetParamArrayObj(map, prefix + "BasicFilters.", this.BasicFilters);
        }
    }
}

