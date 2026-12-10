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

namespace TencentCloud.Dts.V20180330.Models
{
    using System.Collections.Generic;

    public class DescribeSubscribesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Data subscription instance ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubscribeId")]
        public string SubscribeId{ get; set; }

        /// <summary>
        /// Data subscription instance name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubscribeName")]
        public string SubscribeName{ get; set; }

        /// <summary>
        /// ID of bound database instance
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// Data subscription instance channel ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelId")]
        public string ChannelId{ get; set; }

        /// <summary>
        /// Billing mode filter. Default value: 1 (pay-as-you-go)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayType")]
        public string PayType{ get; set; }

        /// <summary>
        /// Subscribed database product, such as MySQL
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Product")]
        public string Product{ get; set; }

        /// <summary>
        /// Data subscription instance status. Valid values: creating, normal, isolating, isolated, offlining
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string[] Status{ get; set; }

        /// <summary>
        /// Data subscription instance configuration status. Valid values: unconfigure, configuring, configured
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubsStatus")]
        public string[] SubsStatus{ get; set; }

        /// <summary>
        /// Starting offset of returned results
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// Number of results to be returned at a time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// Sorting order. Valid values: DESC, ASC. Default value: DESC, indicating descending by creation time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderDirection")]
        public string OrderDirection{ get; set; }

        /// <summary>
        /// Tag filtering condition
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagFilters")]
        public TagFilter[] TagFilters{ get; set; }

        /// <summary>
        /// Subscription instance edition. `txdts`: legacy data subscription; `kafka`: data subscription in Kafka edition
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubscribeVersion")]
        public string SubscribeVersion{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SubscribeId", this.SubscribeId);
            this.SetParamSimple(map, prefix + "SubscribeName", this.SubscribeName);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "ChannelId", this.ChannelId);
            this.SetParamSimple(map, prefix + "PayType", this.PayType);
            this.SetParamSimple(map, prefix + "Product", this.Product);
            this.SetParamArraySimple(map, prefix + "Status.", this.Status);
            this.SetParamArraySimple(map, prefix + "SubsStatus.", this.SubsStatus);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "OrderDirection", this.OrderDirection);
            this.SetParamArrayObj(map, prefix + "TagFilters.", this.TagFilters);
            this.SetParamSimple(map, prefix + "SubscribeVersion", this.SubscribeVersion);
        }
    }
}

