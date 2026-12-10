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

namespace TencentCloud.Mongodb.V20190725.Models
{
    using System.Collections.Generic;

    public class ParamTpl : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Parameter template name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TplName")]
        public string TplName{ get; set; }

        /// <summary>
        /// Parameter template ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TplId")]
        public string TplId{ get; set; }

        /// <summary>
        /// Database versions applicable to the parameter template.
        /// - MONGO_36_WT: Version of the MongoDB 3.6 WiredTiger storage engine.
        /// - MONGO_40_WT: Version of the MongoDB 4.0 WiredTiger storage engine.
        /// - MONGO_42_WT: Version of the MongoDB 4.2 WiredTiger storage engine.
        /// - MONGO_44_WT: Version of the MongoDB 4.4 WiredTiger storage engine.
        /// - MONGO_50_WT: Version of the MongoDB 5.0 WiredTiger storage engine.
        /// - MONGO_60_WT: version of the MongoDB 6.0 WiredTiger storage engine.
        /// - MONGO_70_WT: version of the MongoDB 7.0 WiredTiger storage engine.
        /// - MONGO_80_WT: version of the MongoDB 8.0 WiredTiger storage engine.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MongoVersion")]
        public string MongoVersion{ get; set; }

        /// <summary>
        /// Database type that the parameter template applies to.
        /// - REPLSET: replica set instance.
        /// - SHARD: shard instance.
        /// - STANDALONE: Single-node instance.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterType")]
        public string ClusterType{ get; set; }

        /// <summary>
        /// Parameter template description.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TplDesc")]
        public string TplDesc{ get; set; }

        /// <summary>
        /// Template type.
        /// - DEFAULT: System default template.
        /// - CUSTOMIZE: custom template.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TplType")]
        public string TplType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TplName", this.TplName);
            this.SetParamSimple(map, prefix + "TplId", this.TplId);
            this.SetParamSimple(map, prefix + "MongoVersion", this.MongoVersion);
            this.SetParamSimple(map, prefix + "ClusterType", this.ClusterType);
            this.SetParamSimple(map, prefix + "TplDesc", this.TplDesc);
            this.SetParamSimple(map, prefix + "TplType", this.TplType);
        }
    }
}

