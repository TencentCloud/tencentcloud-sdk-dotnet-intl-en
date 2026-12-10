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

namespace TencentCloud.Sqlserver.V20180328.Models
{
    using System.Collections.Generic;

    public class ModifyDataBaseTuple : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Subscription Relationship to be Modified
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatabaseTuple")]
        public DatabaseTuple DatabaseTuple{ get; set; }

        /// <summary>
        /// Modified subscription relationship. Takes effect when DeleteDataBasesTuple is false
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewDatabaseTuple")]
        public DatabaseTuple NewDatabaseTuple{ get; set; }

        /// <summary>
        /// Whether to delete the subscription relationship. When this option is true, NewDatabaseTuple is invalid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeleteDataBasesTuple")]
        public bool? DeleteDataBasesTuple{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "DatabaseTuple.", this.DatabaseTuple);
            this.SetParamObj(map, prefix + "NewDatabaseTuple.", this.NewDatabaseTuple);
            this.SetParamSimple(map, prefix + "DeleteDataBasesTuple", this.DeleteDataBasesTuple);
        }
    }
}

