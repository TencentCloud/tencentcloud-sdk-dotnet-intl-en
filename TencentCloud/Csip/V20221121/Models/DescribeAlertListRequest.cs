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

    public class DescribeAlertListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Tag search filter.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filter")]
        public Filter Filter{ get; set; }

        /// <summary>
        /// <p>Member id of the organization account.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string[] MemberId{ get; set; }

        /// <summary>
        /// Member ID of the Called Group Account
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperatedMemberId")]
        public string[] OperatedMemberId{ get; set; }

        /// <summary>
        /// <p>0: all by default; 1: asset ID; 2: domain.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetType")]
        public long? AssetType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Filter.", this.Filter);
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
            this.SetParamArraySimple(map, prefix + "OperatedMemberId.", this.OperatedMemberId);
            this.SetParamSimple(map, prefix + "AssetType", this.AssetType);
        }
    }
}

