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

namespace TencentCloud.Cdwdoris.V20211228.Models
{
    using System.Collections.Generic;

    public class DescribeQueryAnalyseRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Instance ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// Use the user who has corresponding permissions for operations. If the TCHouse-D cluster uses a kernel account registered by a CAM user, you do not need to fill it in.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserName")]
        public string UserName{ get; set; }

        /// <summary>
        /// Password corresponding to the user. If the TCHouse-D cluster uses a kernel account registered by a CAM user, you do not need to fill it in.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PassWord")]
        public string PassWord{ get; set; }

        /// <summary>
        /// Start time of operation period
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// End time of operation period.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// SQL fragments (fuzzy query supported)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SQLFragment")]
        public string SQLFragment{ get; set; }

        /// <summary>
        /// Catalog filter condition
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogFilter")]
        public string CatalogFilter{ get; set; }

        /// <summary>
        /// Database name filter condition
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatabaseFilter")]
        public string DatabaseFilter{ get; set; }

        /// <summary>
        /// SQL type filter criteria
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SQLTypeFilter")]
        public string SQLTypeFilter{ get; set; }

        /// <summary>
        /// Sorting field
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SortField")]
        public string SortField{ get; set; }

        /// <summary>
        /// Sorting order: asc (ascending) or desc (descending)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SortOrder")]
        public string SortOrder{ get; set; }

        /// <summary>
        /// Minimum query execution time, in milliseconds.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryTime")]
        public ulong? QueryTime{ get; set; }

        /// <summary>
        /// Page number, defaults to 1.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNum")]
        public ulong? PageNum{ get; set; }

        /// <summary>
        /// Number of records per page, defaults to 10.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public ulong? PageSize{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "UserName", this.UserName);
            this.SetParamSimple(map, prefix + "PassWord", this.PassWord);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "SQLFragment", this.SQLFragment);
            this.SetParamSimple(map, prefix + "CatalogFilter", this.CatalogFilter);
            this.SetParamSimple(map, prefix + "DatabaseFilter", this.DatabaseFilter);
            this.SetParamSimple(map, prefix + "SQLTypeFilter", this.SQLTypeFilter);
            this.SetParamSimple(map, prefix + "SortField", this.SortField);
            this.SetParamSimple(map, prefix + "SortOrder", this.SortOrder);
            this.SetParamSimple(map, prefix + "QueryTime", this.QueryTime);
            this.SetParamSimple(map, prefix + "PageNum", this.PageNum);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
        }
    }
}

