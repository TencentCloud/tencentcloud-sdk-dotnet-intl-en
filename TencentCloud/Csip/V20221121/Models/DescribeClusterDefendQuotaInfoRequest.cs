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

    public class DescribeClusterDefendQuotaInfoRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// List of AppIDs of the accounts to which the clusters to be protected belong. The maximum number is the number of member accounts accessible to the current account. Duplicate values are automatically deduplicated. The value cannot be 0 and must be within the range of member accounts accessible to the current account. If this parameter is not specified, the member account corresponding to MemberId is used (if MemberId is not specified, the current logged-in account is used). You can obtain this value from the AppID field in the response of DescribeClusterListV2.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppIDList")]
        public long?[] AppIDList{ get; set; }

        /// <summary>
        /// <p>Member id of the organization account.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string[] MemberId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "AppIDList.", this.AppIDList);
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
        }
    }
}

