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

namespace TencentCloud.Trocket.V20230308.Models
{
    using System.Collections.Generic;

    public class MigrationTaskItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Task ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// Instance ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 0 - not specified (existing).
        /// Metadata import.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }

        /// <summary>
        /// Total number of topics.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicNum")]
        public long? TopicNum{ get; set; }

        /// <summary>
        /// Total Number of Consumer Groups
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupNum")]
        public long? GroupNum{ get; set; }

        /// <summary>
        /// Task status. 0: migrating; 1: migration successful; 2: migration completed, with only part of the data migrated.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// Creation time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public long? CreateTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "TopicNum", this.TopicNum);
            this.SetParamSimple(map, prefix + "GroupNum", this.GroupNum);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
        }
    }
}

