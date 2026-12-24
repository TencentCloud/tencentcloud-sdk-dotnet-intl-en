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

    public class DescribeEdrAlertListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Member id of the group account.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string[] MemberId{ get; set; }

        /// <summary>
        /// <p>Filter criteria. Supported Name values are as follows:<br/>[Resource attribute filtering] (prefix fuzzy match; the backend automatically queries assets and filters by instance)<br/>InstanceName - string - optional - Asset name (prefix match)<br/>InstanceID - string - optional - Instance ID (prefix match)<br/>IP - string - optional - IP address, supporting private/public IPs (prefix match)<br/>Tags - string - optional - Tencent Cloud tag, in the format tagKey$tagValue (effective only in single-account scenarios)<br/>CSIPTag - string - optional - Security Center tag name (prefix match, matching Chinese/English fields based on the language environment)<br/>AssetTagIds - string - optional - Security Center asset tag ID (exact match, with an OR relationship between multiple tag IDs; tag IDs can be obtained through the asset center tag tree API DescribeAssetTagTree)<br/>[Container dimension filtering] (prefix fuzzy match; only container alerts are returned after a match)<br/>ClusterName - string - optional - Cluster name (prefix match)<br/>ContainerName - string - optional - Container name (prefix match)<br/>[Alert field filtering] (exact match, supporting multiple values)<br/>Status - int - optional - Processing status<br/>Level - int - optional - Threat level<br/>AlertCategory - string - optional - Alert category<br/>AlertSubType - string - optional - Alert subtype<br/>AttackStage - string - optional - Attack stage<br/>DetectMode - string - optional - Detection mode<br/>AlertSource - string - optional - Alert source (HOST/CONTAINER)<br/>AlertId - string - optional - Alert ID<br/>InstanceId - string - optional - Instance ID (exact match)<br/>ContainerId - string - optional - Container ID (exact match)<br/>ClusterId - string - optional - Cluster ID (exact match)<br/>[Time range]<br/>StartTime - string - optional - Start time, in the format 2006-01-02 15:04:05 (default: last 180 days)<br/>EndTime - string - optional - End time, in the format 2006-01-02 15:04:05 (default: current time)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public EDRFilter[] Filters{ get; set; }

        /// <summary>
        /// <p>Maximum number of entries to return. Default value: 10. Maximum value: 100.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// <p>Offset. Default value: 0.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// <p>Sorting order: [ASC: ascending | DESC: descending]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Order")]
        public string Order{ get; set; }

        /// <summary>
        /// <p>Optional sorting column: [LatestDetectTime]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("By")]
        public string By{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Order", this.Order);
            this.SetParamSimple(map, prefix + "By", this.By);
        }
    }
}

